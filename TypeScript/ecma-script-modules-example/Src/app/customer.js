"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
console.log("Customer Module Started!");
const person_1 = __importDefault(require("./person"));
class Customer extends person_1.default {
    constructor(fname, lname, city) {
        super(fname, lname, city);
        console.log('Customer class Constructor Executed');
    }
}
exports.default = Customer;
// export default new Customer("No Name" , "No NAme" , "No City");
console.log("Customer Module is Ended!");
//# sourceMappingURL=customer.js.map