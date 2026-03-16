// Object.create Pattern — config inheritance without classes
// Child configs inherit from base, overriding only what differs
const baseConfig = Object.freeze({
  apiUrl: 'http://localhost:5040/api',
  timeout: 5000,
  retries: 3,
  headers: { 'Content-Type': 'application/json' },

  getEndpoint(path) {
    return `${this.apiUrl}/${path}`;
  },
});

// Development config inherits from base
// Object.defineProperty is needed because Object.freeze on the prototype
// makes inherited data properties non-writable via simple assignment.
const devConfig = Object.create(baseConfig);
Object.defineProperty(devConfig, 'debug', { value: true, enumerable: true, writable: true, configurable: true });
Object.defineProperty(devConfig, 'timeout', { value: 10000, enumerable: true, writable: true, configurable: true });

// Production config inherits from base
const prodConfig = Object.create(baseConfig);
Object.defineProperty(prodConfig, 'apiUrl', { value: 'https://api.example.com/api', enumerable: true, writable: true, configurable: true });
Object.defineProperty(prodConfig, 'retries', { value: 5, enumerable: true, writable: true, configurable: true });

function getConfig(env = 'development') {
  return env === 'production' ? prodConfig : devConfig;
}

export { baseConfig, devConfig, prodConfig, getConfig };
