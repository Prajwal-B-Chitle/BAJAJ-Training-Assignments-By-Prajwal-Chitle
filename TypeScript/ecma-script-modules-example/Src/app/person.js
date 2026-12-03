"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
console.log("Person Module Started!");
class Person {
    firstName;
    lastName;
    city;
    constructor(firstName, lastName, city) {
        this.firstName = firstName;
        this.lastName = lastName;
        this.city = city;
        console.log('Person Class Constructor Executed !');
    }
    getPersonInfo() {
        return `Person ${this.firstName} ${this.lastName} lives in City ${this.city} !`;
    }
}
exports.default = Person;
console.log("Person Module is Ended!");
//# sourceMappingURL=person.js.map