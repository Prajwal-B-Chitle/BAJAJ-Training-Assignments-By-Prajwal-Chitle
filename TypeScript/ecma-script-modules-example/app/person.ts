console.log("Person Module Started!");

export default class Person {
    constructor(public firstName : string , public lastName : string , public city : string){
        console.log('Person Class Constructor Executed !');
    }
    getPersonInfo():string{
        return `Person ${this.firstName} ${this.lastName} lives in City ${this.city} !`;
    }
}

console.log("Person Module is Ended!")