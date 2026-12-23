namespace InfinityLanguageStudio.Host.Shared;

public static class HostConfig
{
    public static class Resource
    {
        public static class Api
        {
            public static class AspCore
            {
                public static class Ils
                {
                    public const string ResourceName = "asp-core-web-api-service";
                }
            }
            public static class Strapi
            {
                public static class Ils
                {
                    public const string ResourceName = "strapiwebapiservice";
                    public const string ProjectPath = "../../../services/web-api/InfinityLanguageStudio.Service.WebApi.Strapi";
                }
            }
        }

        public static class Client
        {
            public static class Blazor
            {
                public const string ResourceName = "blazor-web-client";
            }
            public static class Angular
            {
                public const string ResourceName = "angularwebclient";
                public const string ProjectPath = "../../../clients/web/InfinityLanguageStudio.Client.Web.Angular";
            }
        }

        public static class Database
        {
            public static class Postgres
            {
                public const string ResourceName = "postgres";
            }

            public static class Ils
            {
                public const string ResourceName = "ilsdb";
            }
        }

        public static class Cache
        {
            public static class Redis
            {
                public const string ResourceName = "redis-cache";
            }
        }
    }

    public static class Environment
    {
        public static class Variable
        {
            public static class WebApiAdmin
            {
                public static class UserName
                {
                    public const string EnvVarName = "WebApiAdminUserName";
                    public const string DefaultValue = "Admin";
                }

                public static class Password
                {
                    public const string EnvVarName = "WebApiAdminPassword";
                    public const string SettingName = "WebApiService:Administrator:Password";
                }

                public static class Email
                {
                    public const string EnvVarName = "WebApiAdminEmail";
                }
            }

            public static class DefaultSmtpClient
            {
                public static class Host
                {
                    public const string EnvVarName = "DefaultSmtpClientHost";
                }

                public static class Port
                {
                    public const string EnvVarName = "DefaultSmtpClientPort";
                }

                public static class Secure
                {
                    public const string EnvVarName = "DefaultSmtpClientSecure";
                    public const string DefaultValue = "false";
                }

                public static class UserName
                {
                    public const string EnvVarName = "DefaultSmtpClientUserName";
                }

                public static class Password
                {
                    public const string EnvVarName = "DefaultSmtpClientPassword";
                }

                public static class From
                {
                    public const string EnvVarName = "DefaultSmtpClientFrom";
                }

                public static class ReplyTo
                {
                    public const string EnvVarName = "DefaultSmtpClientReplyTo";
                }
            }

            public static class Google
            {
                public static class JSMaps
                {
                    public static class ApiKey
                    {
                        public const string EnvVarName = "GoogleMapsApiKey";
                    }
                }
            }

            public static class App
            {
                public static class State
                {
                    public const string EnvVarName = "AppState";
                    public const string DefaultValue = PossibleValues.Mock;

                    public static class PossibleValues
                    {
                        public const string Mock = "Mock";
                        public const string Production = "Prod";
                    }
                }
            }

            public static class Jwt
            {
                public static class Key
                {
                    public const string EnvVarName = "JwtKey";
                    public const string SettingName = "WebApiService:Jwt:Key";
                }

                public static class Issuer
                {
                    public const string EnvVarName = "JwtIssuer";
                }

                public static class Audience
                {
                    public const string EnvVarName = "JwtAudience";
                }
            }

            public static class Resource
            {
                public static class Client
                {
                    public static class Angular
                    {
                        public static class Url
                        {
                            public const string EnvVarName = "AngularClientUrl";
                        }
                    }
                }
            }

            public static class Strapi
            {
                public static class Common
                {
                    public static class Host
                    {
                        public const string EnvVarName = "HOST";
                        public const string DefaultValue = "0.0.0.0";
                    }

                    public static class Port
                    {
                        public const string EnvVarName = "PORT";
                        public const string DefaultValue = "1337";
                    }
                }

                public static class Settings
                {
                    public static class AppKeys
                    {
                        public const string EnvVarName = "APP_KEYS";
                    }
                    public static class ApiTokenSalt
                    {
                        public const string EnvVarName = "API_TOKEN_SALT";
                    }
                    public static class AdminJwtSecret
                    {
                        public const string EnvVarName = "ADMIN_JWT_SECRET";
                    }
                    public static class TransferTokenSalt
                    {
                        public const string EnvVarName = "TRANSFER_TOKEN_SALT";
                    }
                    public static class EncryptionKey
                    {
                        public const string EnvVarName = "ENCRYPTION_KEY";
                    }

                    public static class AllowedHost
                    {
                        public const string EnvVarName = "ALLOWED_HOSTS";
                        public const string DefaultValue = "*";
                    }

                    public static class CorsOrigins
                    {
                        public const string EnvVarName = "CORS_ORIGINS";
                        public const string DefaultValue = "+";
                    }
                }

                public static class Database
                {
                    public static class DatabaseClient
                    {
                        public const string EnvVarName = "DATABASE_CLIENT";
                        public const string DefaultValue = "sqlite";
                    }
                    public static class DatabaseHost
                    {
                        public const string EnvVarName = "DATABASE_HOST";
                        public const string DefaultValue = null;
                    }
                    public static class DatabasePort
                    {
                        public const string EnvVarName = "DATABASE_PORT";
                        public const string DefaultValue = null;
                    }
                    public static class DatabaseName
                    {
                        public const string EnvVarName = "DATABASE_NAME";
                        public const string DefaultValue = "ilsdb";
                    }
                    public static class DatabaseUsername
                    {
                        public const string EnvVarName = "DATABASE_USERNAME";
                        public const string DefaultValue = null;
                    }
                    public static class DatabasePassword
                    {
                        public const string EnvVarName = "DATABASE_PASSWORD";
                        public const string DefaultValue = null;
                    }
                    public static class DatabaseSsl
                    {
                        public const string EnvVarName = "DATABASE_SSL";
                        public const string DefaultValue = "false";
                    }
                    public static class DatabaseFilename
                    {
                        public const string EnvVarName = "DATABASE_FILENAME";
                        public const string DefaultValue = ".tmp/data.db";
                    }
                }

                public static class Jwt
                {
                    public static class JwtSecret
                    {
                        public const string EnvVarName = "JWT_SECRET";
                    }
                }
            }
        }
    }
}
