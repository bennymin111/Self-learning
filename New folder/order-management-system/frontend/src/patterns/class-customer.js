// Class Pattern — ES6 class syntax with static factory method
class Customer {
  #email; // private field

  constructor(id, name, email) {
    this.id = id;
    this.name = name;
    this.#email = email;
    this.orders = [];
    this.createdAt = new Date();
  }

  get email() { return this.#email; }

  set email(value) {
    if (!value.includes('@')) throw new Error('Invalid email');
    this.#email = value;
  }

  addOrder(order) {
    this.orders.push(order);
  }

  getTotalSpent() {
    return this.orders.reduce((sum, o) => sum + (o.total || 0), 0);
  }

  // Static factory method — alternative to constructor
  static fromApi(data) {
    const customer = new Customer(data.id, data.name, data.email);
    if (data.orders) customer.orders = data.orders;
    return customer;
  }

  toJSON() {
    return { id: this.id, name: this.name, email: this.#email, orderCount: this.orders.length };
  }
}

export { Customer };
