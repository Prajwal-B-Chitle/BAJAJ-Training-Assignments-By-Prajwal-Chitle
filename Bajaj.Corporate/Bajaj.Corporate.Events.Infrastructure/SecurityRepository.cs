using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bajaj.Corporate.Events.Infrastructure;

public class SecurityRepository(DbContext dbContext) : ISecurityRepository
{
    public async Task<User> AuthenticateCredentials(string userName)
    {
        //var loggedInUser = from authUser in dbContext.Users
        //                   where authUser.UserName == userName
        //                   select authUser;

        //// return dbContext.Users.Include(user => user.Role).Select(u => u.UserName == userName).SingleOrDefaultAsync();
        //return await loggedInUser.SingleOrDefaultAsync();

        return await dbContext.Users.Include(user => user.Role).SingleOrDefaultAsync(u => u.UserName == userName);

    }
}