using BagCollection.DataAccess.Repository.IRepository;
using BagCollection.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BagCollection.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class CartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public ShoppingCartVM ShoppingCartVM { get; set; }
         public int OrderTotal { get; set; }
        public CartController(IUnitOfWork unitOfWork)
        {

            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
			var claimsIdentity = (ClaimsIdentity)User.Identity;
			var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            ShoppingCartVM = new ShoppingCartVM()
            {
                ListCart = _unitOfWork.ShoppinCart.GetAll(u => u.ApplicationUserId == claim.Value,
               includeProperties: "Product"),
                OrderHeader = new()
            };
            foreach(var cart in ShoppingCartVM.ListCart)
            {
                cart.Price = cart.Product.ListPrice;
                ShoppingCartVM.OrderHeader.OrderTotal += (cart.Price * cart.Count);
            }
			return View(ShoppingCartVM);
        }


        public IActionResult Plus(int cartId)
        {
            var cart = _unitOfWork.ShoppinCart.GetFirstOrDefault(u => u.Id == cartId);
            _unitOfWork.ShoppinCart.IncrementCount(cart, 1);
            _unitOfWork.Save();
            return RedirectToAction(nameof(Index));

        }
		public IActionResult Minus(int cartId)
		{
			var cart = _unitOfWork.ShoppinCart.GetFirstOrDefault(u => u.Id == cartId);
            if (cart.Count <= 1)
            {
                _unitOfWork.ShoppinCart.Remove(cart);

            }
            else
            {

                _unitOfWork.ShoppinCart.DecrementCount(cart, 1);
            }
			_unitOfWork.Save();
			return RedirectToAction(nameof(Index));

		}
		public IActionResult Remove(int cartId)
		{
			var cart = _unitOfWork.ShoppinCart.GetFirstOrDefault(u => u.Id == cartId);
			_unitOfWork.ShoppinCart.Remove(cart);
			_unitOfWork.Save();
			return RedirectToAction(nameof(Index));

		}

		public IActionResult Summary()
		{
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            ShoppingCartVM = new ShoppingCartVM()
            {
                ListCart = _unitOfWork.ShoppinCart.GetAll(u => u.ApplicationUserId == claim.Value,
               includeProperties: "Product"),
                OrderHeader = new()
            };
            ShoppingCartVM.OrderHeader.ApplicationUser = _unitOfWork.ApplicationUser.GetFirstOrDefault(
                u => u.Id == claim.Value);
            ShoppingCartVM.OrderHeader.Name = ShoppingCartVM.OrderHeader.ApplicationUser.Name;
            ShoppingCartVM.OrderHeader.PhoneNumber = ShoppingCartVM.OrderHeader.ApplicationUser.PhoneNumber;
            ShoppingCartVM.OrderHeader.StreetAddress = ShoppingCartVM.OrderHeader.ApplicationUser.StreetAddress;
            ShoppingCartVM.OrderHeader.City = ShoppingCartVM.OrderHeader.ApplicationUser.City;
            ShoppingCartVM.OrderHeader.State = ShoppingCartVM.OrderHeader.ApplicationUser.State;
            ShoppingCartVM.OrderHeader.PostalCode = ShoppingCartVM.OrderHeader.ApplicationUser.PostalCode;

            foreach (var cart in ShoppingCartVM.ListCart)
            {
                cart.Price = cart.Product.ListPrice;
                ShoppingCartVM.OrderHeader.OrderTotal += (cart.Price * cart.Count);
            }
            return View(ShoppingCartVM);
		}
	}
}
