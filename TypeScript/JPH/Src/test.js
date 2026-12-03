import { Posts } from "./posts.js";
import { Comments } from "./comments.js";
import { Todos } from "./todos.js";
import { Users, Address, Geo, Company } from "./users.js";
import { getAll, getById } from "./api.js";
// Testing Posts
let post = new Posts(1, 1, "TypeScript", "Learning TypeScript");
post.title = "Updated Title";
// Testing Comments
let comment = new Comments(1, 1, "Rahul", "rahul@example.com", "Good Post");
// Testing Todos
let todo = new Todos(1, 1, "Complete Assignment", false);
todo.completed = true;
// Testing Constructor 1
let user1 = new Users(1, "Rahul");
// Testing Constructor 2
let geo = new Geo("18.5204", "73.8567");
let address = new Address("MG Road", "101", "Pune", "411001", geo);
let company = new Company("ABC Technologies", "Innovation", "Software");
let user2 = new Users(2, "Amit", "amit123", "amit@example.com", address, "9876543210", "example.com", company);
// Display Data
console.log(post.getPostInfo());
console.log(comment.getCommentInfo());
console.log(todo.getTodoInfo());
// Testing Constructor Overloading
console.log(user1.getUserInfo());
console.log(user2.getUserInfo());
async function test() {
    // Fetch all objects
    let posts = await getAll("posts");
    console.log(posts);
    let comments = await getAll("comments");
    console.log(comments);
    let todos = await getAll("todos");
    console.log(todos);
    let users = await getAll("users");
    console.log(users);
    // Fetch single objects
    let post = await getById("posts", 1);
    console.log(post);
    let comment = await getById("comments", 1);
    console.log(comment);
    let todo = await getById("todos", 1);
    console.log(todo);
    let user = await getById("users", 1);
    console.log(user);
}
test();
//# sourceMappingURL=test.js.map