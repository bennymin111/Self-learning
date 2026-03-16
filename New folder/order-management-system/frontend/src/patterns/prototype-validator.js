// Prototype Pattern — Object.create() for prototypal inheritance chain
const Validator = {
  errors: null,

  init(rules = {}) {
    this.rules = rules;
    this.errors = [];
    return this;
  },

  validate(data) {
    this.errors = [];
    for (const [field, rule] of Object.entries(this.rules)) {
      if (rule.required && !data[field]) {
        this.errors.push(`${field} is required`);
      }
      if (rule.minLength && data[field]?.length < rule.minLength) {
        this.errors.push(`${field} must be at least ${rule.minLength} characters`);
      }
      if (rule.pattern && !rule.pattern.test(data[field])) {
        this.errors.push(`${field} format is invalid`);
      }
    }
    return this.errors.length === 0;
  },

  isValid() { return this.errors?.length === 0; },
};

// Create specialized validators via prototype chain
function createOrderValidator() {
  const validator = Object.create(Validator);
  validator.init({
    customerName: { required: true, minLength: 2 },
    email: { required: true, pattern: /^[^\s@]+@[^\s@]+\.[^\s@]+$/ },
  });
  return validator;
}

function createProductValidator() {
  const validator = Object.create(Validator);
  validator.init({
    name: { required: true, minLength: 1 },
    price: { required: true },
  });
  return validator;
}

export { Validator, createOrderValidator, createProductValidator };
