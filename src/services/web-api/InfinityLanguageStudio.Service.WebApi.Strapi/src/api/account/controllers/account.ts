/**
 * account controller
 */

type ID = number;

function SuccessOutcome(message: string | null = null)
{
    return { "status": 1, "message": message }
};

function SuccessResult(value: any, message: string | null = null)
{
    return { "status": 1, "value": value, "message": message }
};

function FailureOutcome(message: string | null = null)
{
    return { "status": 2, "message": message }
};

function FailureResult(value: any, message: string | null = null)
{
    return { "status": 2, "value": value, "message": message }
};

import jwt from "jsonwebtoken";
import { CLAIM_EMAIL, CLAIM_ID, CLAIM_ROLE, CLAIM_USERNAME } from '../../../utils/constants'
import { UserConverter, UserEntity } from '../../app-user/controllers/app-user'
import crypto from 'crypto';

export default {
  async signUp(ctx) {
    if (!ctx.request.body?.data)
    {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome('No request data');
        return;
    }

    const { username, email, password, role } = ctx.request.body.data;
    if (!username || !email || !password || !role)
    {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome('Invalid request body');
        return;
    }

    const emailExists = await strapi.db.query('plugin::users-permissions.user').findOne({ where: { email } });
    if (emailExists)
    {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome('User already exists');
        return;
    }

    const usernameExists = await strapi.db.query('plugin::users-permissions.user').findOne({ where: { username } });
    if (usernameExists)
    {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Username already exists');
      return;
    }

    const userRole = await strapi.db.query('plugin::users-permissions.role').findOne({ where: { name: role } });
    if (!userRole)
    {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome('Role not found role: ' + role);
        return;
    }

    const userToAdd = {
      username,
      email,
      password,
      role: userRole.id, 
    };

    const user = await strapi.plugins['users-permissions'].services.user.add(userToAdd);
    
    ctx.response.body = SuccessOutcome();
  },

  async signIn(ctx) {
    if (!ctx.request.body?.data) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('No request data');
      return;
    }

    const { username, password } = ctx.request.body.data;
    if (!username || !password) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Username or password missing');
      return;
    }

    const user = await strapi.db.query('plugin::users-permissions.user').findOne(
        {
            where: { username },
            populate: [ 'role' ],
        });
    if (!user) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('User not found');
      return;
    }

    const validPassword = await strapi.plugins['users-permissions'].services.user.validatePassword(password, user.password);
    if (!validPassword) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Invalid password');
      return;
    }

    const payload = {
      [CLAIM_ID]: String(user.id),
      [CLAIM_USERNAME]: user.username,
      [CLAIM_EMAIL]: user.email,
      [CLAIM_ROLE]: user.role ? user.role.name : null,
    };

const token = jwt.sign(
  payload,
  process.env.JwtKey || "CHANGE_ME",
  {
    expiresIn: "1h",
    issuer: process.env.JwtIssuer || "my-issuer",
    audience: process.env.JwtAudience || "my-audience",
  }
);

    ctx.response.body = SuccessResult(token); 
  },

  async signOut(ctx) {
    ctx.response.body = SuccessOutcome('Logged out successfully');
  },

  async getCurrentAppUser(ctx) {
    const authHeader = ctx.request.header?.authorization || ctx.request.headers?.authorization;

    if (!authHeader || !authHeader.startsWith('Bearer ')) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('User is not authenticated');
      return;
    }

    const token = authHeader.substring('Bearer '.length).trim();
    let payload: any;
    try {
      payload = jwt.verify(token, process.env.JwtKey || 'CHANGE_ME', {
        issuer: process.env.JwtIssuer || 'my-issuer',
        audience: process.env.JwtAudience || 'my-audience',
      });
    } catch (err: any) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Could not get user identity');
      return;
    }

    const userIdClaim = payload?.[CLAIM_ID];
    const userNameClaim = payload?.[CLAIM_USERNAME];

    if (!userIdClaim && !userNameClaim) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Could not get user name');
      return;
    }

    try {
      let user: any | null = null;
      if (userIdClaim) {
        const idNum = Number(userIdClaim);
if (!idNum || Number.isNaN(idNum)) {
  ctx.response.status = 400;
  ctx.response.body = FailureOutcome("Valid numeric id is required");
  return;
}
      }
      if (!user && userNameClaim) {
        const users = await strapi.entityService.findMany('plugin::users-permissions.user', {
          filters: { username: userNameClaim },
          populate: { role: true, person: true },
        });
        user = Array.isArray(users) && users.length > 0 ? users[0] : null;
      }

      if (!user) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome('Could not find user by id.');
        return;
      }

      const dto = UserConverter.toModel(user as UserEntity);
      ctx.response.status = 200;
      ctx.response.body = SuccessResult(dto);
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },
  
  async getCurrentAppUserToken(ctx) {
    const authHeader = ctx.request.header?.authorization || ctx.request.headers?.authorization;

    if (!authHeader || !authHeader.startsWith('Bearer ')) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('User is not authenticated');
      return;
    }

    const token = authHeader.substring('Bearer '.length).trim();
    let payload: any;
    try {
      payload = jwt.verify(token, process.env.JwtKey || 'CHANGE_ME', {
        issuer: process.env.JwtIssuer || 'my-issuer',
        audience: process.env.JwtAudience || 'my-audience',
      });
    } catch (err: any) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Could not get user identity');
      return;
    }

    const userId = payload?.[CLAIM_ID];
    if (!userId) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Could not get user id');
      return;
    }

    const newPayload = {
      [CLAIM_ID]: userId,
      [CLAIM_USERNAME]: payload?.[CLAIM_USERNAME] ?? null,
      [CLAIM_EMAIL]: payload?.[CLAIM_EMAIL] ?? null,
      [CLAIM_ROLE]: payload?.[CLAIM_ROLE] ?? null,
    };

    const newToken = jwt.sign(
      newPayload,
      process.env.JwtKey || 'CHANGE_ME',
      {
        expiresIn: '1h',
        issuer: process.env.JwtIssuer || 'my-issuer',
        audience: process.env.JwtAudience || 'my-audience',
      }
    );

    ctx.response.status = 200;
    ctx.response.body = SuccessResult(newToken);
  },
  
  async deleteUser(ctx) {
    const rawId = ctx.request.body?.id;
    const id = Number(rawId);

    if (!rawId || !id || Number.isNaN(id)) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Valid numeric id is required');
      return;
    }

const filterId = id as ID;

    try {
      const user = await strapi.db
        .query('plugin::users-permissions.user')
        .findOne({ where: { id: filterId } });
      if (!user) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome(`User with id '${rawId}' not found`);
        return;
      }

      await strapi.db
        .query('plugin::users-permissions.user')
        .delete({ where: { id: filterId } });

      ctx.response.status = 200;
      ctx.response.body = SuccessOutcome('User deleted successfully');
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async sendEmailConfirmation(ctx) {
    const data = ctx.request.body?.data;
    const rawId = data?.userId;
    const id = Number(rawId);

    if (!rawId || !id || Number.isNaN(id)) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Valid numeric id is required');
      return;
    }

const filterId = id as ID;

    try {
      const user = await strapi.db
        .query('plugin::users-permissions.user')
        .findOne({ where: { id: filterId } }) as any;

      if (!user) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome('Could not find user by id.');
        return;
      }

      if (!user.email) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome('Email is not defined');
        return;
      }

      if (user.confirmed) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome('Email is already confirmed');
        return;
      }

      const token = crypto.randomBytes(32).toString('hex');

      await strapi.entityService.update('plugin::users-permissions.user', id, {
        data: { confirmationToken: token },
      });

      const angularUrl = process.env.AngularClientUrl || '';
      const encodedEmail = encodeURIComponent(user.email);
      const encodedToken = encodeURIComponent(token);
      const confirmLink = `${angularUrl}/confirm-email?email=${encodedEmail}&token=${encodedToken}`;

      const subject = 'Email Confirmation';
      const html = `
        <html>
            <body style='font-family: Arial, sans-serif;'>
                <div style='background-color: #f0f0f0; padding: 20px;'>
                    <h1 style='color: #0070c0;'>Infinity Studio Email Confirmation</h1>
                    <p>Hi ${user.username ?? 'user'}!</p>
                    <p>To confirm your email, follow the <a href='${confirmLink}'>link</a>.</p>
                    <p>Please, don't share any of your private information.</p>
                </div>
            </body>
        </html>`;

      try {
        await strapi.plugin('email').service('email').send({
          to: user.email,
          subject,
          html,
        });
      } catch (emailErr: any) {
        ctx.response.status = 500;
        ctx.response.body = FailureOutcome(emailErr.message || 'Failed to send email');
        return;
      }

      ctx.response.status = 200;
      ctx.response.body = SuccessOutcome('Email confirmation link sent');
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async confirmEmail(ctx) {
    const data = ctx.request.body?.data;
    const email = data?.email;
    const token = data?.token;

    if (!email) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Email is required');
      return;
    }
    if (!token) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Token is required');
      return;
    }

    try {
      const users = await strapi.entityService.findMany('plugin::users-permissions.user', {
        filters: { email },
        limit: 1,
      }) as any[];

      const user = Array.isArray(users) && users.length > 0 ? users[0] : null;
      if (!user) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome('Could not find user by email.');
        return;
      }

      if (user.confirmed) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome('Email is already confirmed');
        return;
      }

      if (!user.confirmationToken || user.confirmationToken !== token) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome('Could not confirm email');
        return;
      }

      await strapi.entityService.update('plugin::users-permissions.user', user.id, {
        data: { confirmed: true, confirmationToken: null },
      });

      ctx.response.status = 200;
      ctx.response.body = SuccessOutcome('Email is confirmed');
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async forgotPassword(ctx) {
    const data = ctx.request.body?.data;
    const email = data?.email;

    if (!email) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Email is required');
      return;
    }

    try {
      const users = await strapi.entityService.findMany('plugin::users-permissions.user', {
        filters: { email },
        limit: 1,
      }) as any[];

      const user = Array.isArray(users) && users.length > 0 ? users[0] : null;
      if (!user) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome('Could not find user by email.');
        return;
      }

      if (user.confirmed === false) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome('User email is not confirmed');
        return;
      }

      const token = crypto.randomBytes(32).toString('hex');

      await strapi.entityService.update('plugin::users-permissions.user', user.id, {
        data: { resetPasswordToken: token },
      });

      const angularUrl = process.env.AngularClientUrl || process.env.ANGULAR_CLIENT_URL || process.env.CLIENT_URL || '';
      const encodedUserId = encodeURIComponent(String(user.id));
      const encodedToken = encodeURIComponent(token);
      const resetLink = `${angularUrl}/reset-password?userId=${encodedUserId}&token=${encodedToken}`;

      const subject = 'Password Reset';
      const html = `
        <html>
           <body style='font-family: Arial, sans-serif;'>
               <div style='background-color: #f0f0f0; padding: 20px;'>
                   <h1 style='color: #0070c0;'>Infinity Studio Password Reset</h1>
                   <p>Hi ${user.username ?? 'user'}!</p>
                   <p>To reset your password, follow the <a href='${resetLink}'>link</a>.</p>
                   <p>Please, don't share any of your private information.</p>
                   <p style='color: #FF0000;'>If you didn't send a message about password recovery, don't click on the link.</p>
               </div>
           </body>
        </html>`;

      try {
        await strapi.plugin('email').service('email').send({
          to: user.email,
          subject,
          html,
        });
      } catch (emailErr: any) {
        ctx.response.status = 500;
        ctx.response.body = FailureOutcome(emailErr.message || 'Failed to send email');
        return;
      }

      ctx.response.status = 200;
      ctx.response.body = SuccessOutcome('Password reset link was send to email');
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },

  async resetPassword(ctx) {
    const data = ctx.request.body?.data;
    const rawUserId = data?.userId;
    const token = data?.token;
    const password = data?.password;

    const userId = Number(rawUserId);

    if (!rawUserId || !userId || Number.isNaN(userId)) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Valid numeric id is required');
      return;
    }
    if (!token) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Token is required');
      return;
    }
    if (!password) {
      ctx.response.status = 400;
      ctx.response.body = FailureOutcome('Password is required');
      return;
    }

const filterUserId = userId as ID;

    try {
      const user = await strapi.db
        .query('plugin::users-permissions.user')
        .findOne({ where: { id: filterUserId } }) as any;
      if (!user) {
        ctx.response.status = 404;
        ctx.response.body = FailureOutcome('Could not find user by id.');
        return;
      }

      if (!user.resetPasswordToken || user.resetPasswordToken !== token) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome('Could not reset password');
        return;
      }

      try {
        await strapi.plugins['users-permissions'].services.user.edit(userId, {
          password,
          resetPasswordToken: null,
        });
      } catch (updateErr: any) {
        ctx.response.status = 400;
        ctx.response.body = FailureOutcome(updateErr.message || 'Could not reset password');
        return;
      }

      ctx.response.status = 200;
      ctx.response.body = SuccessOutcome('Password is resetted');
    } catch (err: any) {
      ctx.response.status = 500;
      ctx.response.body = FailureOutcome(err.message || 'Internal server error');
    }
  },
};
