const API_URL = "https://68fa7069ef8b2e621e7ffde5.mockapi.io/Dishes/mexican";
let allItems = [];
let currentEditId = null;
let cart = [];

// Sample Dishes
const sampleDishes = [
  {
    id: "sample1",
    name: "Tacos al Pastor",
    description:
      "Marinated pork with pineapple, cilantro, and onions served on soft corn tortillas",
    ingredients: "Pork, Pineapple, Cilantro, Onions, Corn Tortillas",
    price: 12.99,
    category: "Main",
    image:
      "https://images.unsplash.com/photo-1565299585323-38d6b0865b47?w=600&h=400&fit=crop",
    featured: true,
  },
  {
    id: "sample2",
    name: "Guacamole & Chips",
    description:
      "Fresh avocado dip with lime, cilantro, and jalapeños served with crispy tortilla chips",
    ingredients: "Avocado, Lime, Cilantro, Jalapeños, Tortilla Chips",
    price: 8.99,
    category: "Starters",
    image:
      "https://images.unsplash.com/photo-1534797258760-1bd2cc95a5bd?w=600&h=400&fit=crop",
    featured: true,
  },
  {
    id: "sample3",
    name: "Beef Burrito",
    description:
      "Grilled beef with rice, beans, cheese, lettuce, and sour cream wrapped in a flour tortilla",
    ingredients: "Beef, Rice, Black Beans, Cheese, Lettuce, Sour Cream",
    price: 11.99,
    category: "Main",
    image:
      "https://images.unsplash.com/photo-1626700051175-6818013e1d4f?w=600&h=400&fit=crop",
    featured: false,
  },
  {
    id: "sample4",
    name: "Churros",
    description:
      "Crispy fried dough pastries dusted with cinnamon sugar, served with chocolate sauce",
    ingredients: "Flour, Cinnamon, Sugar, Chocolate",
    price: 6.99,
    category: "Desserts",
    image:
      "https://images.unsplash.com/photo-1551024506-0bccd828d307?w=600&h=400&fit=crop",
    featured: true,
  },
  {
    id: "sample5",
    name: "Margarita",
    description:
      "Classic lime margarita with premium tequila, triple sec, and fresh lime juice",
    ingredients: "Tequila, Triple Sec, Lime Juice, Salt",
    price: 9.99,
    category: "Drinks",
    image:
      "https://images.unsplash.com/photo-1551538827-9c037cb4f32a?w=600&h=400&fit=crop",
    featured: false,
  },
  {
    id: "sample6",
    name: "Quesadillas",
    description:
      "Grilled flour tortilla filled with melted cheese, peppers, and your choice of meat",
    ingredients: "Flour Tortilla, Cheese, Bell Peppers, Chicken",
    price: 10.99,
    category: "Main",
    image:
      "https://images.unsplash.com/photo-1618040996337-56904b7850b9?w=600&h=400&fit=crop",
    featured: false,
  },
];

// Initialize
document.addEventListener("DOMContentLoaded", () => {
  loadItems();
  loadCart();
  updateCartBadge();

  document
    .getElementById("searchInput")
    .addEventListener("input", applyFilters);
  document
    .getElementById("categoryFilter")
    .addEventListener("change", applyFilters);
});

// Cart Functions
function loadCart() {
  const stored = localStorage.getItem("cart");
  if (stored) {
    cart = JSON.parse(stored);
  }
}

function saveCart() {
  localStorage.setItem("cart", JSON.stringify(cart));
}

function addToCart(id) {
  const item = allItems.find((i) => i.id === id);
  if (!item) return;

  const existingItem = cart.find((i) => i.id === id);

  if (existingItem) {
    existingItem.quantity += 1;
  } else {
    cart.push({
      id: item.id,
      name: item.name,
      price: item.price,
      image: item.image,
      quantity: 1,
    });
  }

  saveCart();
  updateCartBadge();
  showToast(`${item.name} added to cart!`, "success");
}

function updateCartBadge() {
  const badge = document.getElementById("cartBadge");
  const totalItems = cart.reduce((sum, item) => sum + item.quantity, 0);

  if (totalItems > 0) {
    badge.textContent = totalItems;
    badge.classList.remove("hidden");
  } else {
    badge.classList.add("hidden");
  }
}

function updateQuantity(id, change) {
  const item = cart.find((i) => i.id === id);
  if (!item) return;

  item.quantity += change;

  if (item.quantity <= 0) {
    cart = cart.filter((i) => i.id !== id);
  }

  saveCart();
  updateCartBadge();
  displayCheckout();
}

function removeFromCart(id) {
  cart = cart.filter((i) => i.id !== id);
  saveCart();
  updateCartBadge();
  displayCheckout();
  showToast("Item removed from cart", "info");
}

function displayCheckout() {
  const container = document.getElementById("checkoutContent");

  if (cart.length === 0) {
    container.innerHTML = `
      <div class="text-center py-5">
        <i class="fas fa-shopping-cart" style="font-size: 4rem; color: #ccc;"></i>
        <h3 class="mt-3">Your cart is empty</h3>
        <p class="text-muted">Add some delicious items to get started!</p>
        <button class="btn btn-primary mt-3" onclick="showPage('menu')">Browse Menu</button>
      </div>
    `;
    return;
  }

  const subtotal = cart.reduce(
    (sum, item) => sum + item.price * item.quantity,
    0
  );
  const tax = subtotal * 0.1;
  const total = subtotal + tax;

  container.innerHTML = `
    <div class="row">
      <div class="col-lg-8">
        <h3 class="mb-4">Shopping Cart</h3>
        ${cart
          .map(
            (item) => `
          <div class="cart-item-card">
            <div class="row align-items-center">
              <div class="col-md-2">
                <img src="${item.image}" alt="${
              item.name
            }" style="width: 100%; border-radius: 8px;">
              </div>
              <div class="col-md-4">
                <h5>${item.name}</h5>
                <p class="text-muted mb-0">${parseFloat(item.price).toFixed(
                  2
                )} each</p>
              </div>
              <div class="col-md-3">
                <div class="quantity-control">
                  <button class="btn btn-sm btn-outline-secondary quantity-btn" onclick="updateQuantity('${
                    item.id
                  }', -1)">
                    <i class="fas fa-minus"></i>
                  </button>
                  <span class="fw-bold">${item.quantity}</span>
                  <button class="btn btn-sm btn-outline-secondary quantity-btn" onclick="updateQuantity('${
                    item.id
                  }', 1)">
                    <i class="fas fa-plus"></i>
                  </button>
                </div>
              </div>
              <div class="col-md-2 text-end">
                <h5 class="item-price mb-0">${(
                  item.price * item.quantity
                ).toFixed(2)}</h5>
              </div>
              <div class="col-md-1 text-end">
                <button class="btn btn-sm btn-danger" onclick="removeFromCart('${
                  item.id
                }')">
                  <i class="fas fa-trash"></i>
                </button>
              </div>
            </div>
          </div>
        `
          )
          .join("")}
      </div>
      
      <div class="col-lg-4">
        <div class="order-summary">
          <h4 class="mb-4">Order Summary</h4>
          <div class="d-flex justify-content-between mb-2">
            <span>Subtotal:</span>
            <span>${subtotal.toFixed(2)}</span>
          </div>
          <div class="d-flex justify-content-between mb-2">
            <span>Tax (10%):</span>
            <span>${tax.toFixed(2)}</span>
          </div>
          <hr>
          <div class="d-flex justify-content-between mb-4">
            <strong>Total:</strong>
            <strong class="item-price">${total.toFixed(2)}</strong>
          </div>
          
          <h5 class="mb-3">Customer Information</h5>
          <form id="checkoutForm">
            <div class="mb-3">
              <input type="text" class="form-control" placeholder="Full Name" required>
            </div>
            <div class="mb-3">
              <input type="email" class="form-control" placeholder="Email" required>
            </div>
            <div class="mb-3">
              <input type="tel" class="form-control" placeholder="Phone Number" required>
            </div>
            <div class="mb-3">
              <textarea class="form-control" placeholder="Delivery Address" rows="3" required></textarea>
            </div>
            <button type="button" class="btn btn-primary w-100 btn-lg" onclick="placeOrder()">
              <i class="fas fa-check-circle"></i> Place Order
            </button>
          </form>
        </div>
      </div>
    </div>
  `;
}

function placeOrder() {
  const form = document.getElementById("checkoutForm");

  if (!form.checkValidity()) {
    form.reportValidity();
    return;
  }

  cart = [];
  saveCart();
  updateCartBadge();

  showToast("Order placed successfully! Thank you for your order.", "success");

  setTimeout(() => {
    showPage("home");
  }, 2000);
}

// Page Navigation
function showPage(page) {
  document.getElementById("homePage").classList.add("hidden");
  document.getElementById("menuPage").classList.add("hidden");
  document.getElementById("detailsPage").classList.add("hidden");
  document.getElementById("adminPage").classList.add("hidden");
  document.getElementById("checkoutPage").classList.add("hidden");

  document
    .querySelectorAll(".nav-link")
    .forEach((link) => link.classList.remove("active"));

  if (page === "home") {
    document.getElementById("homePage").classList.remove("hidden");
    document.querySelectorAll(".nav-link")[0].classList.add("active");
  } else if (page === "menu") {
    document.getElementById("menuPage").classList.remove("hidden");
    document.querySelectorAll(".nav-link")[1].classList.add("active");
    displayMenuItems(allItems);
  } else if (page === "admin") {
    document.getElementById("adminPage").classList.remove("hidden");
    document.querySelectorAll(".nav-link")[2].classList.add("active");
    displayAdminItems();
  } else if (page === "details") {
    document.getElementById("detailsPage").classList.remove("hidden");
  } else if (page === "checkout") {
    document.getElementById("checkoutPage").classList.remove("hidden");
    document.querySelectorAll(".nav-link")[3].classList.add("active");
    displayCheckout();
  }

  window.scrollTo(0, 0);
}

// Load Items from API
async function loadItems() {
  try {
    showSpinner("menuItems");
    showSpinner("carouselContent");

    const response = await axios.get(API_URL);

    if (response.data && response.data.length > 0) {
      allItems = response.data;
    } else {
      allItems = sampleDishes;
      console.log("Using sample dishes - API returned no data");
    }

    displayCarousel();
    displayMenuItems(allItems);
  } catch (error) {
    console.error("Error loading items, using sample data:", error);
    allItems = sampleDishes;
    displayCarousel();
    displayMenuItems(allItems);
  }
}

// Display Carousel
function displayCarousel() {
  const featured = allItems.filter((item) => item.featured).slice(0, 3);
  const container = document.getElementById("carouselContent");

  if (featured.length === 0) {
    container.innerHTML =
      '<div class="carousel-item active"><img src="https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?w=800" alt="Food"><div class="carousel-caption"><h3>Welcome to Fresh Mexican Grill</h3></div></div>';
    return;
  }

  container.innerHTML = featured
    .map(
      (item, index) => `
    <div class="carousel-item ${index === 0 ? "active" : ""}">
      <img src="${item.image}" alt="${item.name}">
      <div class="carousel-caption">
        <h3>${item.name}</h3>
        <p>${item.description}</p>
        <button class="btn btn-primary" onclick="showDetails('${
          item.id
        }')">View Details</button>
      </div>
    </div>
  `
    )
    .join("");
}

// Display Menu Items
function displayMenuItems(items) {
  const container = document.getElementById("menuItems");

  if (items.length === 0) {
    container.innerHTML =
      '<div class="col-12 text-center py-5"><h4>No items found</h4></div>';
    return;
  }

  container.innerHTML = items
    .map(
      (item) => `
    <div class="col-md-4 col-sm-6">
      <div class="item-card">
        <img src="${item.image}" alt="${item.name}">
        <div class="item-card-body">
          <h5>${item.name}</h5>
          <span class="category-badge">${item.category}</span>
          <p class="mt-2 text-muted">${item.description.substring(0, 80)}...</p>
          <div class="d-flex justify-content-between align-items-center">
            <span class="item-price">${parseFloat(item.price).toFixed(2)}</span>
            <button class="btn btn-primary btn-sm" onclick="showDetails('${
              item.id
            }')">
              Details <i class="fas fa-arrow-right"></i>
            </button>
          </div>
        </div>
      </div>
    </div>
  `
    )
    .join("");
}

// Filter Functions
function filterByCategory(category) {
  showPage("menu");
  document.getElementById("categoryFilter").value = category;
  applyFilters();
}

function applyFilters() {
  const searchTerm = document.getElementById("searchInput").value.toLowerCase();
  const category = document.getElementById("categoryFilter").value;
  const minPrice = parseFloat(document.getElementById("minPrice").value) || 0;
  const maxPrice =
    parseFloat(document.getElementById("maxPrice").value) || Infinity;

  const filtered = allItems.filter((item) => {
    const matchesSearch = item.name.toLowerCase().includes(searchTerm);
    const matchesCategory = !category || item.category === category;
    const matchesPrice = item.price >= minPrice && item.price <= maxPrice;
    return matchesSearch && matchesCategory && matchesPrice;
  });

  displayMenuItems(filtered);
}

// Show Item Details
function showDetails(id) {
  const item = allItems.find((i) => i.id === id);
  if (!item) return;

  const container = document.getElementById("detailsContent");
  container.innerHTML = `
    <div class="row">
      <div class="col-md-6">
        <img src="${item.image}" alt="${item.name}" class="details-img">
      </div>
      <div class="col-md-6">
        <span class="category-badge">${item.category}</span>
        <h1 class="mt-3">${item.name}</h1>
        <h2 class="item-price mb-4">${parseFloat(item.price).toFixed(2)}</h2>
        <h5>Description</h5>
        <p class="mb-4">${item.description}</p>
        ${
          item.ingredients
            ? `
          <h5>Ingredients</h5>
          <p class="mb-4">${item.ingredients}</p>
        `
            : ""
        }
        <button class="btn btn-primary btn-lg" onclick="addToCart('${
          item.id
        }')">
          <i class="fas fa-shopping-cart"></i> Order Now
        </button>
      </div>
    </div>
  `;

  showPage("details");
}

// Admin Functions
function displayAdminItems() {
  const container = document.getElementById("adminItems");

  if (allItems.length === 0) {
    container.innerHTML = '<p class="text-center">No items to display</p>';
    return;
  }

  container.innerHTML = `
    <div class="table-responsive">
      <table class="table table-hover">
        <thead>
          <tr>
            <th>Image</th>
            <th>Name</th>
            <th>Category</th>
            <th>Price</th>
            <th>Featured</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          ${allItems
            .map(
              (item) => `
            <tr>
              <td><img src="${item.image}" alt="${
                item.name
              }" style="width: 60px; height: 60px; object-fit: cover; border-radius: 8px;"></td>
              <td>${item.name}</td>
              <td><span class="category-badge">${item.category}</span></td>
              <td>${parseFloat(item.price).toFixed(2)}</td>
              <td>${
                item.featured ? '<i class="fas fa-star text-warning"></i>' : ""
              }</td>
              <td>
                <button class="btn btn-sm btn-primary me-2" onclick="editItem('${
                  item.id
                }')">
                  <i class="fas fa-edit"></i> Edit
                </button>
                <button class="btn btn-sm btn-danger" onclick="deleteItem('${
                  item.id
                }')">
                  <i class="fas fa-trash"></i> Delete
                </button>
              </td>
            </tr>
          `
            )
            .join("")}
        </tbody>
      </table>
    </div>
  `;
}

function showAddForm() {
  currentEditId = null;
  document.getElementById("modalTitle").textContent = "Add New Item";
  document.getElementById("itemForm").reset();
  document.getElementById("itemId").value = "";
  new bootstrap.Modal(document.getElementById("itemModal")).show();
}

function editItem(id) {
  const item = allItems.find((i) => i.id === id);
  if (!item) return;

  currentEditId = id;
  document.getElementById("modalTitle").textContent = "Edit Item";
  document.getElementById("itemId").value = item.id;
  document.getElementById("itemName").value = item.name;
  document.getElementById("itemDescription").value = item.description;
  document.getElementById("itemIngredients").value = item.ingredients || "";
  document.getElementById("itemPrice").value = item.price;
  document.getElementById("itemCategory").value = item.category;
  document.getElementById("itemImage").value = item.image;
  document.getElementById("itemFeatured").checked = item.featured || false;

  new bootstrap.Modal(document.getElementById("itemModal")).show();
}

async function saveItem() {
  const form = document.getElementById("itemForm");

  if (!form.checkValidity()) {
    form.reportValidity();
    return;
  }

  const itemData = {
    name: document.getElementById("itemName").value,
    description: document.getElementById("itemDescription").value,
    ingredients: document.getElementById("itemIngredients").value,
    price: parseFloat(document.getElementById("itemPrice").value),
    category: document.getElementById("itemCategory").value,
    image: document.getElementById("itemImage").value,
    featured: document.getElementById("itemFeatured").checked,
  };

  try {
    if (currentEditId) {
      await axios.put(`${API_URL}/${currentEditId}`, itemData);
      showToast("Item updated successfully!", "success");
    } else {
      await axios.post(API_URL, itemData);
      showToast("Item added successfully!", "success");
    }

    bootstrap.Modal.getInstance(document.getElementById("itemModal")).hide();
    await loadItems();
    displayAdminItems();
  } catch (error) {
    console.error("Error saving item:", error);
    showToast("Error saving item", "error");
  }
}

function deleteItem(id) {
  const modal = new bootstrap.Modal(document.getElementById("deleteModal"));
  modal.show();

  document.getElementById("confirmDelete").onclick = async () => {
    try {
      const deleteUrl = `${API_URL}/${id}`;
      console.log("Deleting from URL:", deleteUrl);
      await axios.delete(deleteUrl);
      showToast("Item deleted successfully!", "success");
      modal.hide();
      await loadItems();
      displayAdminItems();
    } catch (error) {
      console.error("Error deleting item:", error);
      console.error("Attempted URL:", `${API_URL}/${id}`);
      showToast(
        "Error deleting item: " + (error.response?.statusText || error.message),
        "error"
      );
    }
  };
}

// Utility Functions
function showSpinner(containerId) {
  const container = document.getElementById(containerId);
  container.innerHTML = `
    <div class="spinner-container">
      <div class="spinner-border" role="status">
        <span class="visually-hidden">Loading...</span>
      </div>
    </div>
  `;
}

function showToast(message, type = "info") {
  const toastEl = document.getElementById("liveToast");
  const toastBody = toastEl.querySelector(".toast-body");

  toastBody.textContent = message;
  toastEl.className = `toast ${
    type === "success"
      ? "bg-success"
      : type === "error"
      ? "bg-danger"
      : "bg-info"
  } text-white`;

  const toast = new bootstrap.Toast(toastEl);
  toast.show();
}
