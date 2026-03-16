import { ApiClient } from '../patterns/module-api-client.js';
import { AppStore } from '../patterns/singleton-store.js';

/**
 * Renders the order list into the given container element.
 * Fetches orders from the API and subscribes to store updates.
 */
export function renderOrderList(container) {
  container.innerHTML = `
    <div class="order-list">
      <h2>Orders</h2>
      <div class="order-list__status">Loading orders...</div>
      <ul class="order-list__items"></ul>
    </div>
  `;

  const statusEl = container.querySelector('.order-list__status');
  const listEl = container.querySelector('.order-list__items');

  function renderOrders(orders) {
    if (orders.length === 0) {
      listEl.innerHTML = '<li class="order-list__empty">No orders found.</li>';
      return;
    }

    listEl.innerHTML = orders
      .map(
        (order) => `
        <li class="order-list__item" data-id="${order.id}">
          <div class="order-list__item-header">
            <span class="order-list__id">#${order.id}</span>
            <span class="order-list__status-badge order-list__status-badge--${order.status || 'pending'}">
              ${order.status || 'pending'}
            </span>
          </div>
          <div class="order-list__item-body">
            <span class="order-list__customer">${order.customerName || order.customerId || 'Unknown'}</span>
            <span class="order-list__total">R ${(order.totalAmount || 0).toFixed(2)}</span>
          </div>
        </li>
      `
      )
      .join('');
  }

  // Subscribe to store updates
  AppStore.subscribe((state) => {
    renderOrders(state.orders);
  });

  // Fetch orders from API
  ApiClient.getOrders()
    .then((orders) => {
      statusEl.textContent = '';
      AppStore.setOrders(orders);
    })
    .catch((err) => {
      statusEl.textContent = `Failed to load orders: ${err.message}`;
      statusEl.classList.add('order-list__error');
    });
}
