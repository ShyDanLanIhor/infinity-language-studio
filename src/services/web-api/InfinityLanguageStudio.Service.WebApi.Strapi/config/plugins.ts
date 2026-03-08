export default ({ env }) => ({
	email: {
		config: {
			provider: 'nodemailer',
			providerOptions: {
				host: env('DefaultSmtpClientHost'),
				port: env.int('DefaultSmtpClientPort', 587),
				secure: env.bool('DefaultSmtpClientSecure', false),
				auth: {
					user: env('DefaultSmtpClientUserName'),
					pass: env('DefaultSmtpClientPassword'),
				},
			},
			settings: {
				defaultFrom: env('DefaultSmtpClientFrom', 'no-reply@example.com'),
				defaultReplyTo: env('DefaultSmtpClientReplyTo', 'support@example.com'),
			},
		},
	},
});
