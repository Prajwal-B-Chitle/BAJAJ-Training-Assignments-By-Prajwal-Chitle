"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Todos = void 0;
const base_js_1 = require("./base.js");
class Todos extends base_js_1.UserContent {
    _completed;
    constructor(id, userId, title, completed) {
        super(id, userId, title);
        this._completed = completed;
    }
    get completed() {
        return this._completed;
    }
    set completed(value) {
        this._completed = value;
    }
    getTodoInfo() {
        return `${this.title} - ${this.completed}`;
    }
}
exports.Todos = Todos;
//# sourceMappingURL=todos.js.map