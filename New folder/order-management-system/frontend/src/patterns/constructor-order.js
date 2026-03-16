// Constructor Pattern — creates objects using `new` keyword
// The constructor function defines the blueprint, `new` creates instances
function Order(id, customerName, items = []) {
  this.id = id;
  this.customerName = customerName;
  this.items = items;
  this.status = 'pending';
  this.createdAt = new Date();
}

Order.prototype.addItem = function(item) {
  this.items.push(item);
};

Order.prototype.getTotal = function() {
  return this.items.reduce((sum, item) => sum + item.price * item.quantity, 0);
};

Order.prototype.updateStatus = function(newStatus) {
  const validTransitions = {
    pending: ['confirmed', 'cancelled'],
    confirmed: ['processing', 'cancelled'],
    processing: ['shipped'],
    shipped: ['delivered'],
  };
  if (!validTransitions[this.status]?.includes(newStatus)) {
    throw new Error(`Cannot transition from ${this.status} to ${newStatus}`);
  }
  this.status = newStatus;
};

export { Order };
