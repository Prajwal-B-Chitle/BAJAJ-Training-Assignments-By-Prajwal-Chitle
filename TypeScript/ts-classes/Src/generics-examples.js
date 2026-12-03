"use strict";
class Employee {
    employeeId;
    employeeName;
    city;
    constructor(employeeId, employeeName, city) {
        this.employeeId = employeeId;
        this.employeeName = employeeName;
        this.city = city;
    }
}
class Order {
    orderId;
    orderDate;
    requiredDate;
    quantity;
    constructor(orderId, orderDate, requiredDate, quantity) {
        this.orderId = orderId;
        this.orderDate = orderDate;
        this.requiredDate = requiredDate;
        this.quantity = quantity;
    }
}
const e1 = new Employee(1000, "Alisha C.", "Mumbai");
const e2 = new Employee(1001, "Manish Kaushik", "Bengaluru");
const o1 = new Order(8976, new Date(), new Date(), 100);
const o2 = new Order(8977, new Date(), new Date(), 12);
class CommonRepository {
    _db = new Array();
    getAll() {
        return this._db;
    }
    getDetails(id) {
        return this._db[0];
    }
    insert(item) {
        this._db.push(item);
    }
    update(item) {
        throw new Error("Method not implemented.");
    }
    delete(id) {
        throw new Error("Method not implemented.");
    }
}
const empCrud = new CommonRepository();
empCrud.insert(e1);
empCrud.insert(e2);
console.log(empCrud.getAll());
console.log(empCrud.getDetails(e1.employeeId));
const orderCrud = new CommonRepository();
orderCrud.insert(o1);
orderCrud.insert(o2);
console.log(orderCrud.getAll());
console.log(orderCrud.getDetails(o1.orderId));
//# sourceMappingURL=generics-examples.js.map