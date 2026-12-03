"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.UserContent = exports.BaseEntity = void 0;
const generic_js_1 = require("./generic.js");
class BaseEntity {
    id;
    constructor(id) {
        this.id = id;
    }
    getId() {
        return this.id;
    }
    static async getAll(resource) {
        return (0, generic_js_1.getAll)(resource);
    }
    static async getById(resource, id) {
        return (0, generic_js_1.getById)(resource, id);
    }
}
exports.BaseEntity = BaseEntity;
class UserContent extends BaseEntity {
    userId;
    _title;
    constructor(id, userId, title) {
        super(id);
        this.userId = userId;
        this._title = title;
    }
    get title() {
        return this._title;
    }
    set title(value) {
        this._title = value;
    }
}
exports.UserContent = UserContent;
//# sourceMappingURL=base.js.map