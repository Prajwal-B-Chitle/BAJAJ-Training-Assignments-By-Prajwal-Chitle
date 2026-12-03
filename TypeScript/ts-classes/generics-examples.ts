class Employee{
    constructor(public employeeId : number , public employeeName : string, public city : string){

    }
}

class Order{
    constructor(public orderId: number , public orderDate : Date , public requiredDate: Date , public quantity : number){

    }
}

const e1 :Employee = new Employee(1000 , "Alisha C.","Mumbai");
const e2 :Employee = new Employee(1001 , "Manish Kaushik","Bengaluru");

const o1: Order = new Order(8976 , new Date(),new Date () , 100);
const o2: Order = new Order(8977 , new Date(),new Date () , 12);

// T = Type
interface CommonCrudOperations<T>{

    getAll():T[];
    getDetails(id : number ):T;
    insert(item :T):void;
    update(item :T):void;
    delete(id:number):void;
}

class CommonRepository<T> implements CommonCrudOperations<T>{

    private _db:Array<T> = new Array<T>();

    getAll(): T[] {
        return this._db;
    }
    getDetails(id: number): T {
        return this._db[0];
    }
    insert(item: T): void {
         this._db.push(item);
    }
    update(item: T): void {
        throw new Error("Method not implemented.");
    }
    delete(id: number): void {
        throw new Error("Method not implemented.");
    }

}

const empCrud:CommonCrudOperations<Employee> = new CommonRepository<Employee>();

empCrud.insert(e1);
empCrud.insert(e2);

console.log(empCrud.getAll());
console.log(empCrud.getDetails(e1.employeeId));

const orderCrud :CommonCrudOperations<Order> = new CommonRepository<Order>();
orderCrud.insert(o1);
orderCrud.insert(o2);

console.log(orderCrud.getAll());
console.log(orderCrud.getDetails(o1.orderId));