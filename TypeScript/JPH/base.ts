import { getAll, getById } from "./generic.js";

export class BaseEntity {

    constructor(public id: number) {
    }

    getId(): number {
        return this.id;
    }

    static async getAll<T>(
        resource: string
    ): Promise<T[]> {

        return getAll<T>(resource);
    }

    static async getById<T>(
        resource: string, id: number
    ): Promise<T> {

        return getById<T>(resource, id);
    }
}

export class UserContent extends BaseEntity {

    private _title: string;

    constructor(
        id: number,
        public userId: number,
        title: string
    ) {
        super(id);
        this._title = title;
    }

    get title(): string {
        return this._title;
    }

    set title(value: string) {
        this._title = value;
    }
}