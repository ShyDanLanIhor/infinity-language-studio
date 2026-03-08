export default [
    {
      method: 'GET',
      path: '/lesson-template/retrieve-all',
      handler: 'api::lesson-template.lesson-template.retrieveAll',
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
                    roles : [ "Teacher", "Administrator" ],
                },
            },
        ],
      },
    },
    {
      method: 'POST',
      path: '/lesson-template/retrieve-by-ids',
      handler: 'api::lesson-template.lesson-template.retrieveByIds',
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
                    roles : [ "Teacher", "Administrator" ],
                },
            },
        ],
      },
    },
    {
      method: 'POST',
      path: '/lesson-template/retrieve-by-id',
      handler: 'api::lesson-template.lesson-template.retrieveById',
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
                    roles : [ "Teacher", "Administrator" ],
                },
            },
        ],
      },
    },
    {
      method: 'POST',
      path: '/lesson-template/create',
      handler: 'api::lesson-template.lesson-template.create',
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
                    roles : [ "Teacher", "Administrator" ],
                },
            },
        ],
      },
    },
    {
      method: 'PUT',
      path: '/lesson-template/update',
      handler: 'api::lesson-template.lesson-template.update',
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
                    roles : [ "Teacher", "Administrator" ],
                },
            },
        ],
      },
    },
    {
      method: 'POST',
      path: '/lesson-template/delete-by-id',
      handler: 'api::lesson-template.lesson-template.deleteById',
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
                    roles : [ "Teacher", "Administrator" ],
                },
            },
        ],
      },
    },
    {
        method: 'POST',
        path: '/lesson-template/get-by-user-id',
        handler: 'api::lesson-template.lesson-template.getByUserId',
        config: { auth: false }
    },
  ];