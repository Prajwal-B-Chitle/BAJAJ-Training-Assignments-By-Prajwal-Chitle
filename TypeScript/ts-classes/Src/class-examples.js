"use strict";
//How to write class in typescript
// class Person{
//     constructor(fname?:string , lname?:string , city?:string){
//         this.firstName = fname;
//         this.lastName = lname;
//         this.city = city;
//     }
//     firstName : string | undefined;
//     lastName : string| undefined;
//     city : string| undefined;
//     getPersonInfo():string{
//         return `Person ${this.firstName} ${this.lastName} lives in city ${this.city} !`
//     }
// }
// const person : Person = new Person("Manish","Sharma","Delhi");
// // person.firstName = "Alisha";
// // person.lastName = "C.";
// // person.city = "Mumbai";
// console.log(person.getPersonInfo());
// console.log(typeof(Person));
//Constructor Property Syntax
// abstract class Person{
//     constructor(public firstName?:string,public lastName?:string,public city?:string){
//         console.log("Person Class Constructor Executed!")
//     }
//     protected _socialId:number;
//     private _address:string;
//     get address():string{
//         console.log("Address getter is executed");
//         return this._address;
//     }
//     set address(value:string){
//         console.log('Address Setter is Executed !');
//         this._address = value;
//     }
//     getPersonInfo():string{
//         return `Person ${this.firstName} ${this.lastName} lives in city ${this.city}!`;
//     }
//     abstract changeAddress(oldAddress :string , newAddress:string):boolean;
// }
// //IS-A relationship
// class Customer extends Person{
//     constructor(){
//         super()
//         console.log("Customer Class Constructor Executed")
//     }
//     changeAddress(oldAddress: string, newAddress: string): boolean {
//         throw new Error("Method not implemented.");
//     }
//     customerId :number;
// }
// // const person:Person = new Person("Rohit","Wakade","Pune");
// const customer : Customer = new Customer();
// customer.address="Mooncity , A8/404";
// console.log(customer.getPersonInfo());
// console.log(customer.address);
// console.log(typeof(Person));
class Counter {
    static Count = 1;
    static incrementCounter() {
        return this.Count++;
    }
}
console.log(Counter.incrementCounter());
console.log(Counter.incrementCounter());
console.log(Counter.incrementCounter());
const counter = new Counter();
class Parent {
}
class Child extends Parent {
}
class GrandChild extends Child {
}
//# sourceMappingURL=class-examples.js.map