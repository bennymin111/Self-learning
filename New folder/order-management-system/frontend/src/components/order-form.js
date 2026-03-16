import { createOrderValidator } from '../patterns/prototype-validator.js';

/**
 * Renders an order creation form into the given container.
 * @param {HTMLElement} container - DOM element to render into
 * @param {function} onSubmit - Callback receiving the validated form data
 */
export function renderOrderForm(container, onSubmit) {
  container.innerHTML = `
    <form class="order-form">
      <h2>Create Order</h2>
      <div class="order-form__field">
        <label for="customerName">Customer Name</label>
        <input type="text" id="customerName" name="customerName" required minlength="2" />
      </div>
      <div class="order-form__field">
        <label for="email">Email</label>
        <input type="email" id="email" name="email" required />
      </div>
      <div class="order-form__field">
        <label for="productName">Product</label>
        <input type="text" id="productName" name="productName" required />
      </div>
      <div class="order-form__field">
        <label for="quantity">Quantity</label>
        <input type="number" id="quantity" name="quantity" min="1" value="1" required />
      </div>
      <div class="order-form__field">
        <label for="price">Unit Price (R)</label>
        <input type="number" id="price" name="price" min="0" step="0.01" required />
      </div>
      <div class="order-form__errors"></div>
      <button type="submit" class="order-form__submit">Place Order</button>
    </form>
  `;

  const form = container.querySelector('.order-form');
  const errorsEl = container.querySelector('.order-form__errors');

  form.addEventListener('submit', (e) => {
    e.preventDefault();

    const data = Object.fromEntries(new FormData(form));
    const validator = createOrderValidator();

    if (!validator.validate(data)) {
      errorsEl.innerHTML = validator.errors
        .map((err) => `<p class="order-form__error">${err}</p>`)
        .join('');
      return;
    }

    errorsEl.innerHTML = '';

    const orderData = {
      customerName: data.customerName,
      email: data.email,
      items: [
        {
          productName: data.productName,
          quantity: parseInt(data.quantity, 10),
          unitPrice: parseFloat(data.price),
          currency: 'ZAR',
        },
      ],
    };

    if (typeof onSubmit === 'function') {
      onSubmit(orderData);
    }

    form.reset();
  });
}
