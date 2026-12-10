using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC___Session_1.Context;
using MVC___Session_1.Entities;
using MVC___Session_1.Repositoriies;
using MVC___Session_1.Repositoriies.Classes;
using MVC___Session_1.Repositoriies.Interfaces;
using MVC___Session_1.ViewModels.Plan;

namespace MVC___Session_1.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        // Depend on Abstraction [Interface]-> IPlanRepository
        public PlanController(IPlanRepository planRepo , 
                                              IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        // BaseUrl/Plan/Index
        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetAllAsync();

            var plansVM = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return View(plansVM);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id ,CancellationToken ct) 
        {
            // Get Plan by Id from Database
            var plan = await planRepo.GetPlanByIdAsync(id, ct);
            if(plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            // Check If Plan Have Current Membership
            var HasMembership = await membershipRepo.AnyAsync(M=> M.PlanId == id && M.EndDate > DateTime.Now);
            if(HasMembership)
            {
                // Error Message to User
                return RedirectToAction(nameof(Index));
            }
            //Index
            // ViewModel --> PlanViewModel
            // Cast From Plan --> PlanViewModel
            EditPlanViewModel planVM = new EditPlanViewModel()
            {
                
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,

            };

            return View(planVM);
        }

        [HttpPost]
        public async Task <IActionResult> Edit(int id ,EditPlanViewModel plan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(plan);
            


            var planDB = await planRepo.GetPlanByIdAsync(id, ct);


            if(planDB is null || !planDB.IsActive)
            {
                //Errorn Message
                return RedirectToAction(nameof(Index));
            }
            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (HasMembership)
            {
                // Error Message to User
                return RedirectToAction(nameof(Index));
            }

            // plan Ready to Update
            // Apply update 
            planDB.Price = plan.Price;
            planDB.DurationDays = plan.DurationDays;
            planDB.Description = plan.Description;
            planDB.UpdatedAt = DateTime.Now;

            // Update Local --> App
            // Update Database -- > Save Changes();
            var result = await planRepo.UpdateAsync( ct);
            if(result > 0)
            {
                // Success Message
                return RedirectToAction(nameof(Index));
            }
           
            ModelState.AddModelError("", "Failed to update plan, Try again later");
            return View(plan);
        }  

    }
}
