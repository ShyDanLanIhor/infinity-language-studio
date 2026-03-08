export default [
  {
    method: 'GET',
    path: '/person/retrieve-all',
    handler: 'api::person.person.retrieveAll',
    config: { auth: false },
  },
  {
    method: 'POST',
    path: '/person/retrieve-by-ids',
    handler: 'api::person.person.retrieveByIds',
    config: { auth: false },
  },
  {
    method: 'POST',
    path: '/person/retrieve-by-id',
    handler: 'api::person.person.retrieveById',
    config: { auth: false },
  },
  {
    method: 'POST',
    path: '/person/create',
    handler: 'api::person.person.create',
    config: { auth: false },
  },
  {
    method: 'PUT',
    path: '/person/update',
    handler: 'api::person.person.update',
    config: { auth: false },
  },
  {
    method: 'POST',
    path: '/person/delete-by-id',
    handler: 'api::person.person.deleteById',
    config: { auth: false },
  },

  //
  // APP ROUTES
  //
  {
    method: 'GET',
    path: '/app-person/retrieve-all',
    handler: 'api::person.person.retrieveAllApp',
    config: { auth: false },
  },
  {
    method: 'POST',
    path: '/app-person/retrieve-by-ids',
    handler: 'api::person.person.retrieveByIdsApp',
    config: { auth: false },
  },
  {
    method: 'POST',
    path: '/app-person/retrieve-by-id',
    handler: 'api::person.person.retrieveByIdApp',
    config: { auth: false },
  },
  {
    method: 'POST',
    path: '/app-person/create',
    handler: 'api::person.person.createApp',
    config: { auth: false },
  },
  {
    method: 'PUT',
    path: '/app-person/update',
    handler: 'api::person.person.updateApp',
    config: { auth: false },
  },
  {
    method: 'POST',
    path: '/app-person/delete-by-id',
    handler: 'api::person.person.deleteByIdApp',
    config: { auth: false },
  },
  {
    method: 'POST',
    path: '/app-person/get-by-user-id',
    handler: 'api::person.person.getByUserIdApp',
    config: { auth: false },
  },
  {
    method: 'POST',
    path: '/app-person/get-by-role',
    handler: 'api::person.person.getByRoleApp',
    config: { auth: false },
  },
];
