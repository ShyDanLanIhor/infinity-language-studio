export default [
    {
        method: 'GET',
        path: '/app-user/retrieve-all',
        handler: 'api::app-user.app-user.retrieveAll',
        config: { auth: false }
    },
    {
        method: 'POST',
        path: '/app-user/retrieve-by-ids',
        handler: 'api::app-user.app-user.retrieveByIds',
        config: { auth: false }
    },
    {
        method: 'POST',
        path: '/app-user/retrieve-by-id',
        handler: 'api::app-user.app-user.retrieveById',
        config: { auth: false }
    },
    {
        method: 'POST',
        path: '/app-user/create',
        handler: 'api::app-user.app-user.create',
        config: { auth: false }
    },
    {
        method: 'PUT',
        path: '/app-user/update',
        handler: 'api::app-user.app-user.update',
        config: { auth: false }
    },
    {
        method: 'POST',
        path: '/app-user/delete-by-id',
        handler: 'api::app-user.app-user.deleteById',
        config: { auth: false }
    },
  ];