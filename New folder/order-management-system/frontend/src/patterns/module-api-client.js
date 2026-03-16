// Module Pattern (IIFE) — encapsulates private state, exposes public API
// The closure creates a private scope that cannot be accessed externally
const ApiClient = (() => {
  // Private state
  let baseUrl = 'http://localhost:5040/api';
  let requestCount = 0;

  // Private function
  async function request(method, endpoint, body = null) {
    requestCount++;
    const options = {
      method,
      headers: { 'Content-Type': 'application/json' },
    };
    if (body) options.body = JSON.stringify(body);

    const response = await fetch(`${baseUrl}/${endpoint}`, options);
    if (!response.ok) throw new Error(`HTTP ${response.status}: ${response.statusText}`);
    return response.json();
  }

  // Public API
  return Object.freeze({
    configure(url) { baseUrl = url; },

    getRequestCount() { return requestCount; },

    async getOrders() { return request('GET', 'orders'); },
    async getOrder(id) { return request('GET', `orders/${id}`); },
    async createOrder(data) { return request('POST', 'orders', data); },

    async getCustomers() { return request('GET', 'customers'); },
    async createCustomer(data) { return request('POST', 'customers', data); },

    async getProducts() { return request('GET', 'products'); },
    async createProduct(data) { return request('POST', 'products', data); },
    async searchProducts(query) { return request('GET', `products/search?q=${encodeURIComponent(query)}`); },
    async updateOrderStatus(id, status) { return request('PATCH', `orders/${id}/status`, { status }); },
  });
})();

export { ApiClient };
