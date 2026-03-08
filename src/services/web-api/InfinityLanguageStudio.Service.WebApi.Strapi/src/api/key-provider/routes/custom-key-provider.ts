export default [
    {
        method: 'GET',
        path: '/key-provider/get-google-maps-api-key',
        handler: 'api::key-provider.key-provider.getGoogleMapsApiKey',
        config: { auth: false }
    },
];
