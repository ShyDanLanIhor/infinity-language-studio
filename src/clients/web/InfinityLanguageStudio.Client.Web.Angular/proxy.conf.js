module.exports = {
    '/api': {
        target: process.env['services__asp-core-web-api-service__https__0']
             || process.env['services__asp-core-web-api-service__http__0'],
        secure: process.env['NODE_ENV'] !== 'development',
        pathRewrite: {
            '^/api': '',
        },
    },
};
