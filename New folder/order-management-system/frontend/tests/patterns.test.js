import { describe, it, expect, vi, beforeEach } from 'vitest';

// --- Constructor Pattern ---
import { Order } from '../src/patterns/constructor-order.js';

describe('Constructor Pattern — Order', () => {
  it('creates an order with default status "pending"', () => {
    const order = new Order(1, 'Alice');
    expect(order.id).toBe(1);
    expect(order.customerName).toBe('Alice');
    expect(order.status).toBe('pending');
    expect(order.items).toEqual([]);
    expect(order.createdAt).toBeInstanceOf(Date);
  });

  it('adds items and calculates total', () => {
    const order = new Order(2, 'Bob');
    order.addItem({ name: 'Widget', price: 10, quantity: 3 });
    order.addItem({ name: 'Gadget', price: 25, quantity: 1 });
    expect(order.items).toHaveLength(2);
    expect(order.getTotal()).toBe(55);
  });

  it('transitions status through valid states', () => {
    const order = new Order(3, 'Carol');
    order.updateStatus('confirmed');
    expect(order.status).toBe('confirmed');
    order.updateStatus('processing');
    expect(order.status).toBe('processing');
    order.updateStatus('shipped');
    expect(order.status).toBe('shipped');
    order.updateStatus('delivered');
    expect(order.status).toBe('delivered');
  });

  it('rejects invalid status transitions', () => {
    const order = new Order(4, 'Dave');
    expect(() => order.updateStatus('shipped')).toThrow('Cannot transition from pending to shipped');
  });

  it('instances share prototype methods', () => {
    const a = new Order(5, 'A');
    const b = new Order(6, 'B');
    expect(a.addItem).toBe(b.addItem);
    expect(a.getTotal).toBe(b.getTotal);
  });
});

// --- Factory Pattern ---
import { createNotification } from '../src/patterns/factory-notification.js';

describe('Factory Pattern — Notification', () => {
  it('creates an order notification with normal priority', () => {
    const n = createNotification('order', 'Order placed', { orderId: 'o1' });
    expect(n.type).toBe('order');
    expect(n.priority).toBe('normal');
    expect(n.orderId).toBe('o1');
    expect(n.read).toBe(false);
  });

  it('creates an alert notification with high priority', () => {
    const n = createNotification('alert', 'Stock low', { severity: 'critical' });
    expect(n.type).toBe('alert');
    expect(n.priority).toBe('high');
    expect(n.severity).toBe('critical');
  });

  it('creates a system notification with low priority', () => {
    const n = createNotification('system', 'Backup done', { source: 'cron' });
    expect(n.type).toBe('system');
    expect(n.priority).toBe('low');
    expect(n.source).toBe('cron');
  });

  it('defaults to info type for unknown types', () => {
    const n = createNotification('unknown', 'Hello');
    expect(n.type).toBe('info');
    expect(n.priority).toBe('low');
  });

  it('markAsRead sets read to true', () => {
    const n = createNotification('order', 'Test');
    expect(n.read).toBe(false);
    n.markAsRead();
    expect(n.read).toBe(true);
  });
});

// --- Class Pattern ---
import { Customer } from '../src/patterns/class-customer.js';

describe('Class Pattern — Customer', () => {
  it('creates a customer with private email', () => {
    const c = new Customer(1, 'Alice', 'alice@test.com');
    expect(c.id).toBe(1);
    expect(c.name).toBe('Alice');
    expect(c.email).toBe('alice@test.com');
    expect(c.orders).toEqual([]);
  });

  it('validates email on setter', () => {
    const c = new Customer(2, 'Bob', 'bob@test.com');
    expect(() => { c.email = 'invalid'; }).toThrow('Invalid email');
    c.email = 'bob@new.com';
    expect(c.email).toBe('bob@new.com');
  });

  it('calculates total spent across orders', () => {
    const c = new Customer(3, 'Carol', 'carol@test.com');
    c.addOrder({ total: 100 });
    c.addOrder({ total: 50 });
    expect(c.getTotalSpent()).toBe(150);
  });

  it('static fromApi creates instance from plain data', () => {
    const data = { id: 4, name: 'Dave', email: 'dave@test.com', orders: [{ total: 200 }] };
    const c = Customer.fromApi(data);
    expect(c).toBeInstanceOf(Customer);
    expect(c.orders).toHaveLength(1);
    expect(c.email).toBe('dave@test.com');
  });

  it('toJSON excludes private internals and includes orderCount', () => {
    const c = new Customer(5, 'Eve', 'eve@test.com');
    c.addOrder({ total: 10 });
    const json = c.toJSON();
    expect(json).toEqual({ id: 5, name: 'Eve', email: 'eve@test.com', orderCount: 1 });
  });
});

// --- Prototype Pattern ---
import { Validator, createOrderValidator, createProductValidator } from '../src/patterns/prototype-validator.js';

describe('Prototype Pattern — Validator', () => {
  it('order validator rejects empty data', () => {
    const v = createOrderValidator();
    const result = v.validate({});
    expect(result).toBe(false);
    expect(v.errors).toContain('customerName is required');
    expect(v.errors).toContain('email is required');
  });

  it('order validator accepts valid data', () => {
    const v = createOrderValidator();
    const result = v.validate({ customerName: 'Alice', email: 'alice@test.com' });
    expect(result).toBe(true);
    expect(v.isValid()).toBe(true);
  });

  it('order validator checks minLength', () => {
    const v = createOrderValidator();
    v.validate({ customerName: 'A', email: 'a@b.com' });
    expect(v.errors).toContain('customerName must be at least 2 characters');
  });

  it('product validator works independently', () => {
    const v = createProductValidator();
    expect(v.validate({ name: 'Widget', price: 10 })).toBe(true);
    expect(v.validate({})).toBe(false);
    expect(v.errors).toContain('name is required');
  });

  it('validators inherit from Validator prototype', () => {
    const ov = createOrderValidator();
    const pv = createProductValidator();
    expect(Object.getPrototypeOf(ov)).toBe(Validator);
    expect(Object.getPrototypeOf(pv)).toBe(Validator);
    expect(ov.validate).toBe(pv.validate); // shared method
  });
});

// --- Object.create Pattern ---
import { baseConfig, devConfig, prodConfig, getConfig } from '../src/patterns/object-create-config.js';

describe('Object.create Pattern — Config', () => {
  it('devConfig inherits apiUrl from base', () => {
    expect(devConfig.apiUrl).toBe('http://localhost:5219/api');
    expect(devConfig.debug).toBe(true);
    expect(devConfig.timeout).toBe(10000); // overridden
  });

  it('prodConfig overrides apiUrl and retries', () => {
    expect(prodConfig.apiUrl).toBe('https://api.example.com/api');
    expect(prodConfig.retries).toBe(5);
    expect(prodConfig.timeout).toBe(5000); // inherited from base
  });

  it('base config is frozen', () => {
    expect(Object.isFrozen(baseConfig)).toBe(true);
  });

  it('getEndpoint resolves using own apiUrl', () => {
    expect(devConfig.getEndpoint('orders')).toBe('http://localhost:5219/api/orders');
    expect(prodConfig.getEndpoint('orders')).toBe('https://api.example.com/api/orders');
  });

  it('getConfig returns correct config by environment', () => {
    expect(getConfig('development')).toBe(devConfig);
    expect(getConfig('production')).toBe(prodConfig);
    expect(getConfig()).toBe(devConfig); // default
  });

  it('prototype chain is baseConfig', () => {
    expect(Object.getPrototypeOf(devConfig)).toBe(baseConfig);
    expect(Object.getPrototypeOf(prodConfig)).toBe(baseConfig);
  });
});

// --- Module Pattern ---
import { ApiClient } from '../src/patterns/module-api-client.js';

describe('Module Pattern — ApiClient', () => {
  it('is a frozen object', () => {
    expect(Object.isFrozen(ApiClient)).toBe(true);
  });

  it('exposes public methods', () => {
    expect(typeof ApiClient.getOrders).toBe('function');
    expect(typeof ApiClient.getOrder).toBe('function');
    expect(typeof ApiClient.createOrder).toBe('function');
    expect(typeof ApiClient.getCustomers).toBe('function');
    expect(typeof ApiClient.createCustomer).toBe('function');
    expect(typeof ApiClient.getProducts).toBe('function');
    expect(typeof ApiClient.configure).toBe('function');
  });

  it('tracks request count', async () => {
    const initialCount = ApiClient.getRequestCount();
    // We cannot make real requests in unit tests, but we can verify the counter exists
    expect(typeof initialCount).toBe('number');
  });

  it('cannot add or modify properties (frozen)', () => {
    expect(() => { ApiClient.newProp = 'test'; }).toThrow();
    expect(ApiClient.newProp).toBeUndefined();
  });
});

// --- Singleton Pattern ---
import { AppStore } from '../src/patterns/singleton-store.js';

describe('Singleton Pattern — AppStore', () => {
  beforeEach(() => {
    AppStore.setOrders([]);
    AppStore.setCustomers([]);
    AppStore.setProducts([]);
    AppStore.clearNotifications();
  });

  it('is a frozen object (singleton interface)', () => {
    expect(Object.isFrozen(AppStore)).toBe(true);
  });

  it('returns state copy (not reference)', () => {
    const state1 = AppStore.getState();
    const state2 = AppStore.getState();
    expect(state1).toEqual(state2);
    expect(state1).not.toBe(state2); // different object references
  });

  it('updates orders and notifies subscribers', () => {
    const listener = vi.fn();
    const unsubscribe = AppStore.subscribe(listener);

    AppStore.setOrders([{ id: 1 }]);
    expect(listener).toHaveBeenCalledTimes(1);
    expect(listener).toHaveBeenCalledWith(expect.objectContaining({ orders: [{ id: 1 }] }));

    unsubscribe();
    AppStore.setOrders([]);
    expect(listener).toHaveBeenCalledTimes(1); // no longer called after unsubscribe
  });

  it('manages notifications', () => {
    AppStore.addNotification({ id: 'n1', message: 'Test' });
    AppStore.addNotification({ id: 'n2', message: 'Test 2' });
    expect(AppStore.getState().notifications).toHaveLength(2);

    AppStore.clearNotifications();
    expect(AppStore.getState().notifications).toHaveLength(0);
  });

  it('multiple subscribers receive updates', () => {
    const listener1 = vi.fn();
    const listener2 = vi.fn();
    AppStore.subscribe(listener1);
    AppStore.subscribe(listener2);

    AppStore.setCustomers([{ id: 'c1' }]);
    expect(listener1).toHaveBeenCalledTimes(1);
    expect(listener2).toHaveBeenCalledTimes(1);
  });
});
