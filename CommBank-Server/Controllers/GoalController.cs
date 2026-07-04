using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using CommBank.Controllers;
using CommBank.Models;
using CommBank.Services;

namespace CommBank.Tests
{
    public class GoalControllerTests
    {
        private readonly FakeCollections _collections;

        public GoalControllerTests()
        {
            _collections = new FakeCollections();
        }

        // ✅ TEST 1: GetForUser - Returns goals for a specific user
        [Fact]
        public async Task GetForUser_ReturnsGoalsForUser()
        {
            // Arrange
            var goals = _collections.GetGoals();
            var users = _collections.GetUsers();
            IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
            IUsersService usersService = new FakeUsersService(users, users[0]);
            GoalController controller = new GoalController(goalsService, usersService);

            // Set up HttpContext
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            // Act
            var result = await controller.GetForUser(goals[0].UserId!);

            // Assert
            Assert.NotNull(result);

            var resultList = result as List<Goal>;
            Assert.NotNull(resultList);
            
            foreach (Goal goal in resultList!)
            {
                Assert.IsAssignableFrom<Goal>(goal);
                Assert.Equal(goals[0].UserId, goal.UserId);
            }
        }

        // ✅ TEST 2: Get - Returns all goals
        [Fact]
        public async Task Get_ReturnsAllGoals()
        {
            // Arrange
            var goals = _collections.GetGoals();
            var users = _collections.GetUsers();
            IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
            IUsersService usersService = new FakeUsersService(users, users[0]);
            GoalController controller = new GoalController(goalsService, usersService);

            // Act
            var result = await controller.Get();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<List<Goal>>(result);
            Assert.Equal(goals.Count, result.Count);
        }

        // ✅ TEST 3: Get by ID - Returns specific goal
        [Fact]
        public async Task GetById_ReturnsGoal_WhenGoalExists()
        {
            // Arrange
            var goals = _collections.GetGoals();
            var users = _collections.GetUsers();
            IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
            IUsersService usersService = new FakeUsersService(users, users[0]);
            GoalController controller = new GoalController(goalsService, usersService);
            
            var expectedGoal = goals[0];
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            // Act
            var result = await controller.Get(expectedGoal.Id!);

            // Assert
            Assert.NotNull(result);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var actualGoal = Assert.IsType<Goal>(okResult.Value);
            Assert.Equal(expectedGoal.Id, actualGoal.Id);
        }

        // ✅ TEST 4: Get by ID - Returns NotFound when goal doesn't exist
        [Fact]
        public async Task GetById_ReturnsNotFound_WhenGoalDoesNotExist()
        {
            // Arrange
            var goals = _collections.GetGoals();
            var users = _collections.GetUsers();
            IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
            IUsersService usersService = new FakeUsersService(users, users[0]);
            GoalController controller = new GoalController(goalsService, usersService);
            
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            // Act
            var result = await controller.Get("nonexistentid123456789012");

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        // ✅ TEST 5: Update - Updates existing goal
        [Fact]
        public async Task Update_ReturnsNoContent_WhenGoalExists()
        {
            // Arrange
            var goals = _collections.GetGoals();
            var users = _collections.GetUsers();
            IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
            IUsersService usersService = new FakeUsersService(users, users[0]);
            GoalController controller = new GoalController(goalsService, usersService);
            
            var goalToUpdate = goals[0];
            goalToUpdate.Name = "Updated Name";
            
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            // Act
            var result = await controller.Update(goalToUpdate.Id!, goalToUpdate);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        // ✅ TEST 6: Delete - Removes goal
        [Fact]
        public async Task Delete_ReturnsNoContent_WhenGoalExists()
        {
            // Arrange
            var goals = _collections.GetGoals();
            var users = _collections.GetUsers();
            IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
            IUsersService usersService = new FakeUsersService(users, users[0]);
            GoalController controller = new GoalController(goalsService, usersService);
            
            var goalToDelete = goals[0];
            
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            // Act
            var result = await controller.Delete(goalToDelete.Id!);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }
    }

    // 🔧 Helper classes for testing
    public class FakeCollections
    {
        public List<Goal> GetGoals()
        {
            var userId = "testuser123456789012";
            return new List<Goal>
            {
                new Goal
                {
                    Id = "goal12345678901234567890",
                    Name = "Test Goal 1",
                    TargetAmount = 1000,
                    TargetDate = DateTime.Now.AddMonths(6),
                    Balance = 500,
                    Created = DateTime.Now,
                    UserId = userId,
                    TransactionIds = new List<string>(),
                    TagIds = new List<string>()
                },
                new Goal
                {
                    Id = "goal23456789012345678901",
                    Name = "Test Goal 2",
                    TargetAmount = 2000,
                    TargetDate = DateTime.Now.AddMonths(12),
                    Balance = 1000,
                    Created = DateTime.Now,
                    UserId = userId,
                    TransactionIds = new List<string>(),
                    TagIds = new List<string>()
                }
            };
        }

        public List<User> GetUsers()
        {
            return new List<User>
            {
                new User
                {
                    Id = "testuser123456789012",
                    Name = "Test User",
                    Email = "test@example.com",
                    GoalIds = new List<string> { "goal12345678901234567890", "goal23456789012345678901" }
                }
            };
        }
    }

    public class FakeGoalsService : IGoalsService
    {
        private readonly List<Goal> _goals;
        private readonly Goal _defaultGoal;

        public FakeGoalsService(List<Goal> goals, Goal defaultGoal)
        {
            _goals = goals;
            _defaultGoal = defaultGoal;
        }

        public Task<List<Goal>> GetAsync() => Task.FromResult(_goals);

        public Task<Goal?> GetAsync(string id) =>
            Task.FromResult(_goals.Find(g => g.Id == id));

        public Task<List<Goal>?> GetForUserAsync(string userId) =>
            Task.FromResult(_goals.FindAll(g => g.UserId == userId) as List<Goal>);

        public Task CreateAsync(Goal newGoal)
        {
            _goals.Add(newGoal);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(string id, Goal updatedGoal)
        {
            var index = _goals.FindIndex(g => g.Id == id);
            if (index != -1)
            {
                _goals[index] = updatedGoal;
            }
            return Task.CompletedTask;
        }

        public Task RemoveAsync(string id)
        {
            _goals.RemoveAll(g => g.Id == id);
            return Task.CompletedTask;
        }
    }

    public class FakeUsersService : IUsersService
    {
        private readonly List<User> _users;
        private readonly User _defaultUser;

        public FakeUsersService(List<User> users, User defaultUser)
        {
            _users = users;
            _defaultUser = defaultUser;
        }

        public Task<List<User>> GetAsync() => Task.FromResult(_users);

        public Task<User?> GetAsync(string id) =>
            Task.FromResult(_users.Find(u => u.Id == id));

        public Task CreateAsync(User newUser)
        {
            _users.Add(newUser);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(string id, User updatedUser)
        {
            var index = _users.FindIndex(u => u.Id == id);
            if (index != -1)
            {
                _users[index] = updatedUser;
            }
            return Task.CompletedTask;
        }

        public Task RemoveAsync(string id)
        {
            _users.RemoveAll(u => u.Id == id);
            return Task.CompletedTask;
        }
    }
}