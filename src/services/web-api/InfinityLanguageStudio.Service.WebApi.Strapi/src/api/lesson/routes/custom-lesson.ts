export default [
    {
        method: 'GET',
        path: '/lesson/retrieve-all',
        handler: 'api::lesson.lesson.retrieveAll',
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
                        roles : [ "Student", "Teacher", "Administrator" ],
                    },
                },
            ],
        },
    },
    {
        method: 'POST',
        path: '/lesson/retrieve-by-ids',
        handler: 'api::lesson.lesson.retrieveByIds',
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
                        roles : [ "Student", "Teacher", "Administrator" ],
                    },
                },
            ],
        },
    },
    {
        method: 'POST',
        path: '/lesson/retrieve-by-id',
        handler: 'api::lesson.lesson.retrieveById',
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
                        roles : [ "Student", "Teacher", "Administrator" ],
                    },
                },
            ],
        },
    },
    {
        method: 'POST',
        path: '/lesson/create',
        handler: 'api::lesson.lesson.create',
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
        path: '/lesson/update',
        handler: 'api::lesson.lesson.update',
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
        path: '/lesson/delete-by-id',
        handler: 'api::lesson.lesson.deleteById',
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
        path: '/lesson/get-by-user-id',
        handler: 'api::lesson.lesson.getByUserId',
        config: { auth: false }
    },
  ];