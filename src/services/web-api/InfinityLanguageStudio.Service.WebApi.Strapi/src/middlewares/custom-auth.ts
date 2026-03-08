/**
 * `custom-auth` middleware
 */

import jwt from "jsonwebtoken";
import { CLAIM_EMAIL, CLAIM_ID, CLAIM_ROLE, CLAIM_USERNAME } from "../utils/constants";

function FailureOutcome(message: string | null = null)
{
    return { "status": 2, "message": message }
};

export default (config, { strapi }) => {
  return async (ctx, next) => {
    if (!config.authorized)
    {
      await next();
      return;
    }

    const authHeader = ctx.request.header.authorization;
    if (!authHeader) {
      ctx.response.status = 401;
      ctx.response.body = FailureOutcome('Missing authorization header');
      return;
    }

    const token = authHeader.split(' ')[1];
    if (!token) {
      ctx.response.status = 401;
      ctx.response.body = FailureOutcome('Missing token');
      return;
    }

    try {
      const payload = jwt.verify(token, process.env.JwtKey);

      const id = payload[CLAIM_ID];

      const username = payload[CLAIM_USERNAME];

      const email = payload[CLAIM_EMAIL];

      const role = payload[CLAIM_ROLE];

      if (!id) {
        ctx.response.status = 401;
        ctx.response.body = FailureOutcome("Invalid token payload " + token + ' ' + JSON.stringify(payload));
        return;
      }

      const user = await strapi.db.query("plugin::users-permissions.user").findOne({
        where: { id },
        populate: ["role"],
      });

      if (!user) {
        ctx.response.status = 401;
        ctx.response.body = FailureOutcome("User not found");
        return;
      }

      var currentUser = { id, username, email, role };

      ctx.state.user = currentUser;

      await next();
    } catch (err) {
      ctx.response.status = 401;
      ctx.response.body = FailureOutcome('Invalid token');
    }
  };
};
