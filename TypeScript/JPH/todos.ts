import { UserContent } from "./base.js";

export class Todos extends UserContent {
    private _completed: boolean;

    constructor(id: number, userId: number, title: string, completed: boolean) {
        super(id, userId, title);
        this._completed = completed;
    }

    get completed(): boolean {
        return this._completed;
    }

    set completed(value: boolean) {
        this._completed = value;
    }

    getTodoInfo(): string {
        return `${this.title} - ${this.completed}`;
    }
}
