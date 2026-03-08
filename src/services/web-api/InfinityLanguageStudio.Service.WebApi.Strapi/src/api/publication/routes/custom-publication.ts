export default [
    {
      method: 'GET',
      path: '/publication/retrieve-all',
      handler: 'api::publication.publication.retrieveAll',
      config:
      {
        auth: false,
        middlewares:
        [
            {
                name: 'global::custom-auth',
                config:
                {
                    authorized: true,
                    roles : [ "Administrator" ],
                },
            },
        ],
      },
    },
    {
      method: 'POST',
      path: '/publication/retrieve-by-ids',
      handler: 'api::publication.publication.retrieveByIds',
      config:
      {
        auth: false,
        middlewares:
        [
            {
                name: 'global::custom-auth',
                config:
                {
                    authorized: true,
                    roles : [ "Administrator" ],
                },
            },
        ],
      },
    },
    {
      method: 'POST',
      path: '/publication/retrieve-by-id',
      handler: 'api::publication.publication.retrieveById',
      config:
      {
        auth: false,
        middlewares:
        [
            {
                name: 'global::custom-auth',
                config:
                {
                    authorized: true,
                    roles : [ "Administrator" ],
                },
            },
        ],
      },
    },
    {
      method: 'POST',
      path: '/publication/create',
      handler: 'api::publication.publication.create',
      config:
      {
        auth: false,
        middlewares:
        [
            {
                name: 'global::custom-auth',
                config:
                {
                    authorized: true,
                    roles : [ "Administrator" ],
                },
            },
        ],
      },
    },
    {
      method: 'PUT',
      path: '/publication/update',
      handler: 'api::publication.publication.update',
      config:
      {
        auth: false,
        middlewares:
        [
            {
                name: 'global::custom-auth',
                config:
                {
                    authorized: true,
                    roles : [ "Administrator" ],
                },
            },
        ],
      },
    },
    {
      method: 'POST',
      path: '/publication/delete-by-id',
      handler: 'api::publication.publication.deleteById',
      config:
      {
        auth: false,
        middlewares:
        [
            {
                name: 'global::custom-auth',
                config:
                {
                    authorized: true,
                    roles : [ "Administrator" ],
                },
            },
        ],
      },
    },
    {
      method: 'GET',
      path: '/publication/get-all-published',
      handler: 'api::publication.publication.getAllPublished',
      config: { auth: false },
    },
  ];