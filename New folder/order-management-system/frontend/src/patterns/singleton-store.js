// Singleton Pattern — single frozen instance manages app state
// Only one store exists; Object.freeze prevents modification of the interface
const AppStore = (() => {
  let state = {
    orders: [],
    customers: [],
    products: [],
    notifications: [],
  };

  const listeners = new Set();

  function notify() {
    listeners.forEach(fn => fn({ ...state }));
  }

  return Object.freeze({
    getState() { return { ...state }; },

    subscribe(listener) {
      listeners.add(listener);
      return () => listeners.delete(listener);
    },

    setOrders(orders) { state = { ...state, orders }; notify(); },
    setCustomers(customers) { state = { ...state, customers }; notify(); },
    setProducts(products) { state = { ...state, products }; notify(); },

    addNotification(notification) {
      state = { ...state, notifications: [...state.notifications, notification] };
      notify();
    },

    clearNotifications() { state = { ...state, notifications: [] }; notify(); },
  });
})();

export { AppStore };
