// Factory Pattern — creates objects without `new`, encapsulates creation logic
// The factory decides which type to create based on parameters
function createNotification(type, message, options = {}) {
  const base = {
    id: crypto.randomUUID(),
    message,
    timestamp: new Date(),
    read: false,
    markAsRead() { this.read = true; },
  };

  switch (type) {
    case 'order':
      return { ...base, type: 'order', orderId: options.orderId, priority: 'normal' };
    case 'alert':
      return { ...base, type: 'alert', severity: options.severity || 'warning', priority: 'high' };
    case 'system':
      return { ...base, type: 'system', source: options.source || 'system', priority: 'low' };
    default:
      return { ...base, type: 'info', priority: 'low' };
  }
}

export { createNotification };
