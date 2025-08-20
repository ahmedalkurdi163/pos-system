using AutoMapper;
using Domain.Constract;
using Domain.Entities;
using Domain.Models;
using Infrastructure.DTO.ForCreateDTO;
using Infrastructure.DTO.ForUpdateDTO;
using Infrastructure.ViewModels.ModelsWithDetails;
using Infrastructure.ViewModels.ModelWithOutDetails;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Infrastructure.ViewModels.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {

            #region Map For Auth
            CreateMap<ApplicationUser, UserResponse>();
            CreateMap<ApplicationUser, CurrentUserResponse>();
            CreateMap<UserRegisterRequest, ApplicationUser>();
            CreateMap<IdentityRole, RoleResponse>();
            CreateMap<RoleRequest, IdentityRole>();
            #endregion

            #region Map for CreateModels

            CreateMap<AccountForCreate, Account>();
            CreateMap<BranchForCreate, Branch>().ReverseMap();
            CreateMap<CategoryForCreate, Category>();
            CreateMap<ExpenseForCreate, Expense>(); 
            CreateMap<IncomeForCreate, Income>();
            CreateMap<ProductForCreate, Product>();
            CreateMap<SaleForCreate, Sale>();
            CreateMap<SaleItemForCreate, SaleItem>();
            CreateMap<TransactionForCreate, Transaction>();

            #endregion
            
            #region Map for UpdateModels

            CreateMap<AccountForUpdate, Account>();
            CreateMap<BranchForUpdate, Branch>();
            CreateMap<CategoryForUpdate, Category>();
            CreateMap<ExpenseForUpdate, Expense>(); 
            CreateMap<IncomeForUpdate, Income>();
            CreateMap<ProductForUpdate, Product>();
            CreateMap<SaleForUpdate, Sale>();
            CreateMap<SaleItemForUpdate, SaleItem>();
            CreateMap<TransactionForUpdate, Transaction>();

            #endregion

            #region Map For ViewModels WithOut Details 

            CreateMap<Account, AccountWithoutDetails>().ReverseMap();
            CreateMap<Branch, BranchWithoutDetails>().ReverseMap();
            CreateMap<Category, CategoryWithoutDetails>().ReverseMap();
            CreateMap<Expense, ExpenseWithoutDetails>().ReverseMap();
            CreateMap<Income, IncomeWithoutDetails>().ReverseMap();
            CreateMap<Product, ProductWithoutDetails>().ReverseMap();
            CreateMap<Sale, SaleWithoutDetails>().ReverseMap();
            CreateMap<SaleItem, SaleItemWithoutDetails>().ReverseMap();
            CreateMap<Transaction, TransactionWithoutDetails>().ReverseMap();

            #endregion

            #region Map For ViewModels With Details 

            CreateMap<Account, AccountWithDetails>().ReverseMap();
            CreateMap<Branch, BranchWithDetails>().ReverseMap();
            CreateMap<Category, CategoryWithDetails>().ReverseMap();
            CreateMap<Expense, ExpenseWithDetails>().ReverseMap();
            CreateMap<Income, IncomeWithDetails>().ReverseMap();
            CreateMap<Product, ProductWithDetails>().ReverseMap();
            CreateMap<Sale, SaleWithDetails>().ReverseMap();
            CreateMap<SaleItem, SaleItemWithDetails>().ReverseMap();
            CreateMap<Transaction, TransactionWithDetails>().ReverseMap();

            #endregion
        }
    }
}
