import './style.css';
import { ApiClient } from './patterns/module-api-client.js';
import { AppStore } from './patterns/singleton-store.js';
import { createNotification } from './patterns/factory-notification.js';
import { Customer } from './patterns/class-customer.js';
import { Order } from './patterns/constructor-order.js';
import { createOrderValidator } from './patterns/prototype-validator.js';

// ─── Tab Navigation ───────────────────────────────────────────────
document.querySelectorAll('.tab').forEach((btn) => {
  btn.addEventListener('click', () => {
    document.querySelectorAll('.tab').forEach((b) => b.classList.remove('active'));
    document.querySelectorAll('.tab-panel').forEach((p) => p.classList.remove('active'));
    btn.classList.add('active');
    document.getElementById(`tab-${btn.dataset.tab}`).classList.add('active');
  });
});

// ─── Notifications ────────────────────────────────────────────────
const notifContainer = document.getElementById('notifications');

function showNotification(type, message) {
  const notif = createNotification(type, message);
  const el = document.createElement('div');
  el.className = `notification notification--${type}`;
  el.textContent = notif.message;
  notifContainer.appendChild(el);
  setTimeout(() => el.remove(), 4000);
}

// ─── Customers Tab ────────────────────────────────────────────────
const customersPanel = document.getElementById('tab-customers');
customersPanel.innerHTML = `
  <h2>Customers</h2>
  <form id="customer-form" class="form-row">
    <input type="text" name="name" placeholder="Name" required />
    <input type="email" name="email" placeholder="Email" required />
    <input type="text" name="street" placeholder="Street" required />
    <input type="text" name="city" placeholder="City" required />
    <input type="text" name="province" placeholder="Province" required />
    <input type="text" name="postalCode" placeholder="Postal Code" required />
    <input type="text" name="country" placeholder="Country" value="South Africa" required />
    <button type="submit">Add Customer</button>
  </form>
  <table class="data-table" id="customers-table">
    <thead><tr><th>ID</th><th>Name</th><th>Email</th><th>City</th><th>Created</th></tr></thead>
    <tbody></tbody>
  </table>
`;

async function loadCustomers() {
  const customers = await ApiClient.getCustomers();
  AppStore.setCustomers(customers);
  const tbody = document.querySelector('#customers-table tbody');
  tbody.innerHTML = customers.map((c) => `
    <tr>
      <td class="id-cell" title="${c.id}">${c.id.substring(0, 8)}...</td>
      <td>${c.name}</td>
      <td>${c.email}</td>
      <td>${c.shippingAddress?.city || '-'}</td>
      <td>${new Date(c.createdAt).toLocaleDateString()}</td>
    </tr>
  `).join('') || '<tr><td colspan="5">No customers yet</td></tr>';
}

document.getElementById('customer-form').addEventListener('submit', async (e) => {
  e.preventDefault();
  const fd = Object.fromEntries(new FormData(e.target));
  try {
    await ApiClient.createCustomer(fd);
    e.target.reset();
    e.target.querySelector('[name="country"]').value = 'South Africa';
    showNotification('order', 'Customer created');
    await loadCustomers();
  } catch (err) {
    showNotification('alert', `Failed: ${err.message}`);
  }
});

// ─── Products Tab ─────────────────────────────────────────────────
const productsPanel = document.getElementById('tab-products');
productsPanel.innerHTML = `
  <h2>Products</h2>
  <form id="product-form" class="form-row">
    <input type="text" name="name" placeholder="Product Name" required />
    <input type="text" name="description" placeholder="Description" required />
    <input type="number" name="price" placeholder="Price" step="0.01" min="0" required />
    <input type="text" name="currency" placeholder="Currency" value="ZAR" required />
    <input type="number" name="stockQuantity" placeholder="Stock" min="0" required />
    <input type="text" name="category" placeholder="Category" required />
    <button type="submit">Add Product</button>
  </form>
  <table class="data-table" id="products-table">
    <thead><tr><th>ID</th><th>Name</th><th>Price</th><th>Stock</th><th>Category</th></tr></thead>
    <tbody></tbody>
  </table>
`;

async function loadProducts() {
  const products = await ApiClient.getProducts();
  AppStore.setProducts(products);
  const tbody = document.querySelector('#products-table tbody');
  tbody.innerHTML = products.map((p) => `
    <tr>
      <td class="id-cell" title="${p.id}">${p.id.substring(0, 8)}...</td>
      <td>${p.name}</td>
      <td>R ${p.price.toFixed(2)}</td>
      <td>${p.stockQuantity}</td>
      <td>${p.category}</td>
    </tr>
  `).join('') || '<tr><td colspan="5">No products yet</td></tr>';
}

document.getElementById('product-form').addEventListener('submit', async (e) => {
  e.preventDefault();
  const fd = Object.fromEntries(new FormData(e.target));
  fd.price = parseFloat(fd.price);
  fd.stockQuantity = parseInt(fd.stockQuantity, 10);
  try {
    await ApiClient.createProduct(fd);
    e.target.reset();
    e.target.querySelector('[name="currency"]').value = 'ZAR';
    showNotification('order', 'Product created');
    await loadProducts();
  } catch (err) {
    showNotification('alert', `Failed: ${err.message}`);
  }
});

// ─── Orders Tab ───────────────────────────────────────────────────
const ordersPanel = document.getElementById('tab-orders');
ordersPanel.innerHTML = `
  <h2>Orders</h2>
  <form id="order-form" class="form-row">
    <select name="customerId" required><option value="">Select Customer...</option></select>
    <select name="productId" required><option value="">Select Product...</option></select>
    <input type="number" name="quantity" placeholder="Qty" min="1" value="1" required style="width:80px" />
    <input type="text" name="street" placeholder="Street" required />
    <input type="text" name="city" placeholder="City" required />
    <input type="text" name="province" placeholder="Province" required />
    <input type="text" name="postalCode" placeholder="Postal Code" required />
    <button type="submit">Place Order</button>
  </form>
  <table class="data-table" id="orders-table">
    <thead><tr><th>ID</th><th>Customer</th><th>Items</th><th>Total</th><th>Status</th><th>Actions</th></tr></thead>
    <tbody></tbody>
  </table>
`;

function populateDropdowns() {
  const state = AppStore.getState();
  const custSelect = document.querySelector('#order-form [name="customerId"]');
  const prodSelect = document.querySelector('#order-form [name="productId"]');

  custSelect.innerHTML = '<option value="">Select Customer...</option>' +
    state.customers.map((c) => `<option value="${c.id}">${c.name} (${c.email})</option>`).join('');

  prodSelect.innerHTML = '<option value="">Select Product...</option>' +
    state.products.map((p) => `<option value="${p.id}">${p.name} — R ${p.price.toFixed(2)}</option>`).join('');
}

async function loadOrders() {
  const orders = await ApiClient.getOrders();
  AppStore.setOrders(orders);
  renderOrders(orders);
}

function renderOrders(orders) {
  const tbody = document.querySelector('#orders-table tbody');
  const statuses = ['Pending', 'Confirmed', 'Processing', 'Shipped', 'Delivered', 'Cancelled'];

  tbody.innerHTML = orders.map((o) => `
    <tr>
      <td class="id-cell" title="${o.id}">${o.id.substring(0, 8)}...</td>
      <td>${o.customerName || o.customerId?.substring(0, 8)}</td>
      <td>${o.items.map((i) => `${i.productName} x${i.quantity}`).join(', ')}</td>
      <td>R ${o.totalAmount.toFixed(2)}</td>
      <td><span class="badge badge--${o.status.toLowerCase()}">${o.status}</span></td>
      <td>
        <select class="status-select" data-order-id="${o.id}">
          ${statuses.map((s) => `<option value="${s}" ${s === o.status ? 'selected' : ''}>${s}</option>`).join('')}
        </select>
      </td>
    </tr>
  `).join('') || '<tr><td colspan="6">No orders yet</td></tr>';

  // Attach status change handlers
  tbody.querySelectorAll('.status-select').forEach((sel) => {
    sel.addEventListener('change', async (e) => {
      const orderId = e.target.dataset.orderId;
      const newStatus = e.target.value;
      try {
        await ApiClient.updateOrderStatus(orderId, newStatus);
        showNotification('order', `Order status → ${newStatus}`);
        await loadOrders();
      } catch (err) {
        showNotification('alert', `Status update failed: ${err.message}`);
        await loadOrders(); // revert the dropdown
      }
    });
  });
}

document.getElementById('order-form').addEventListener('submit', async (e) => {
  e.preventDefault();
  const fd = Object.fromEntries(new FormData(e.target));

  const orderPayload = {
    customerId: fd.customerId,
    items: [{ productId: fd.productId, quantity: parseInt(fd.quantity, 10) }],
    shippingAddress: {
      street: fd.street,
      city: fd.city,
      province: fd.province,
      postalCode: fd.postalCode,
      country: 'South Africa',
    },
  };

  try {
    await ApiClient.createOrder(orderPayload);
    e.target.reset();
    showNotification('order', 'Order placed!');
    await loadOrders();
  } catch (err) {
    showNotification('alert', `Failed: ${err.message}`);
  }
});

// ─── Initial Load ─────────────────────────────────────────────────
(async () => {
  try {
    await Promise.all([loadCustomers(), loadProducts()]);
    populateDropdowns();
    await loadOrders();

    // Re-populate dropdowns when customers/products change
    AppStore.subscribe((state) => {
      populateDropdowns();
    });
  } catch (err) {
    showNotification('alert', `Failed to load data: ${err.message}`);
  }
})();
