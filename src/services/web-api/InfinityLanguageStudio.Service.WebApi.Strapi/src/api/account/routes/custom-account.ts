export default [
  {
    method: 'POST',
    path: '/account/forgot-password',
    handler: 'api::account.account.forgotPassword',
    config: {
      auth: false,
    },
  },
  {
    method: 'POST',
    path: '/account/reset-password',
    handler: 'api::account.account.resetPassword',
    config: {
      auth: false,
    },
  },
  {
    method: 'POST',
    path: '/account/confirm-email',
    handler: 'api::account.account.confirmEmail',
    config: {
      auth: false,
    },
  },
  {
    method: 'POST',
    path: '/account/send-email-confirmation',
    handler: 'api::account.account.sendEmailConfirmation',
    config: {
      auth: false,
    },
  },
  {
    method: 'GET',
    path: '/account/get-current-app-user',
    handler: 'api::account.account.getCurrentAppUser',
    config: {
      auth: false,
    },
  },
  {
    method: 'GET',
    path: '/account/get-current-app-user-token',
    handler: 'api::account.account.getCurrentAppUserToken',
    config: {
      auth: false,
    },
  },
  {
    method: 'POST',
    path: '/account/delete-user',
    handler: 'api::account.account.deleteUser',
    config: {
      auth: false,
    },
  },
  {
    method: 'POST',
    path: '/account/sign-in',
    handler: 'api::account.account.signIn',
    config: {
      auth: false,
    },
  },
  {
    method: 'POST',
    path: '/account/sign-up',
    handler: 'api::account.account.signUp',
    config: {
      auth: false,
    },
  },
  {
    method: 'POST',
    path: '/account/sign-out',
    handler: 'api::account.account.signOut',
    config: {
        auth: false,
        middlewares: 
        [
            { name: 'global::custom-auth', config: { authorized: true } }
        ],
    },
  },
];