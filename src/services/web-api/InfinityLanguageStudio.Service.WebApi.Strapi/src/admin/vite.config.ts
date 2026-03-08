import { mergeConfig, type UserConfig } from 'vite';

export default (config: UserConfig) => {
  const raw = process.env.ALLOWED_HOSTS;
  const allowAll = raw === '*' || raw === 'true';
  const allowedHosts = allowAll
    ? true
    : (raw ? raw.split(',').map(h => h.trim()).filter(Boolean) : []);

  return mergeConfig(config, {
    server: {
      allowedHosts,
    },
    resolve: {
      alias: { '@': '/src' },
    },
  });
};