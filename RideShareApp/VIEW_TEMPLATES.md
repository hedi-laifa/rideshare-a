# 🎨 View Templates - Quick Reference

## How to Create Remaining Views

Use these templates to quickly create the remaining Razor views. Each template includes:
- HTML structure matching the original React components
- Tailwind CSS classes for styling
- JavaScript for API integration
- Error handling

---

## 1. SearchRides.cshtml

**Location**: `Views/Rides/SearchRides.cshtml`

**Controller**: Create `RidesViewController.cs`:
```csharp
public class RidesViewController : Controller
{
    [HttpGet("/search-rides")]
    public IActionResult SearchRides() => View();
    
    [HttpGet("/rides/{id}")]
    public IActionResult Details(int id) => View();
    
    [HttpGet("/create-ride")]
    [Authorize]
    public IActionResult Create() => View();
}
```

**View Code**:
```cshtml
@{
    ViewData["Title"] = "Search Rides";
}

<div class="container mx-auto px-4 py-8">
    <!-- Search Filters -->
    <div class="bg-white rounded-lg shadow p-6 mb-8">
        <h2 class="text-2xl font-bold mb-4">Search Rides</h2>
        <form id="searchForm" class="grid grid-cols-1 md:grid-cols-6 gap-4">
            <input type="text" name="origin" placeholder="From..." class="px-4 py-2 border rounded-lg" />
            <input type="text" name="destination" placeholder="To..." class="px-4 py-2 border rounded-lg" />
            <input type="date" name="departureDate" class="px-4 py-2 border rounded-lg" />
            <input type="number" name="minSeats" placeholder="Seats" min="1" class="px-4 py-2 border rounded-lg" />
            <input type="number" name="maxPrice" placeholder="Max $" class="px-4 py-2 border rounded-lg" />
            <button type="submit" class="bg-primary text-white px-6 py-2 rounded-lg hover:bg-primary-dark">
                <i class="fas fa-search mr-2"></i>Search
            </button>
        </form>
    </div>

    <!-- Loading State -->
    <div id="loading" class="hidden text-center py-12">
        <i class="fas fa-spinner fa-spin text-4xl text-primary"></i>
        <p class="mt-4 text-slate-600">Searching for rides...</p>
    </div>

    <!-- Results -->
    <div id="results"></div>

    <!-- No Results -->
    <div id="noResults" class="hidden text-center py-12">
        <i class="far fa-sad-tear text-6xl text-slate-300 mb-4"></i>
        <p class="text-slate-600">No rides found. Try adjusting your search criteria.</p>
    </div>
</div>

@section Scripts {
<script>
    let currentPage = 1;
    
    document.getElementById('searchForm').addEventListener('submit', async function(e) {
        e.preventDefault();
        await searchRides();
    });
    
    async function searchRides(page = 1) {
        const form = document.getElementById('searchForm');
        const formData = new FormData(form);
        formData.append('page', page);
        formData.append('pageSize', 10);
        
        const params = new URLSearchParams(formData);
        
        document.getElementById('loading').classList.remove('hidden');
        document.getElementById('results').innerHTML = '';
        document.getElementById('noResults').classList.add('hidden');
        
        try {
            const response = await fetch(`/api/rides?${params}`);
            const data = await response.json();
            
            document.getElementById('loading').classList.add('hidden');
            
            if (data.rides && data.rides.length > 0) {
                displayResults(data.rides);
                displayPagination(data.page, data.totalPages);
            } else {
                document.getElementById('noResults').classList.remove('hidden');
            }
        } catch (error) {
            console.error('Error:', error);
            document.getElementById('loading').classList.add('hidden');
            alert('An error occurred while searching for rides.');
        }
    }
    
    function displayResults(rides) {
        const container = document.getElementById('results');
        container.innerHTML = rides.map(ride => `
            <div class="bg-white rounded-lg shadow hover:shadow-lg transition p-6 mb-4">
                <div class="flex justify-between items-start">
                    <div class="flex-1">
                        <div class="flex items-center mb-3">
                            <i class="fas fa-map-marker-alt text-primary mr-2"></i>
                            <span class="text-lg font-semibold">${ride.origin} → ${ride.destination}</span>
                        </div>
                        <div class="grid grid-cols-2 md:grid-cols-4 gap-4 text-sm text-slate-600 mb-4">
                            <div>
                                <i class="far fa-calendar mr-1"></i>
                                ${new Date(ride.departureTime).toLocaleDateString()}
                            </div>
                            <div>
                                <i class="far fa-clock mr-1"></i>
                                ${new Date(ride.departureTime).toLocaleTimeString([], {hour: '2-digit', minute:'2-digit'})}
                            </div>
                            <div>
                                <i class="fas fa-users mr-1"></i>
                                ${ride.seatsAvailable} seats
                            </div>
                            <div>
                                <i class="fas fa-dollar-sign mr-1"></i>
                                $${ride.price}
                            </div>
                        </div>
                        <div class="flex items-center">
                            <img src="${ride.driver.avatar || '/images/default-avatar.png'}" 
                                 alt="${ride.driver.fullName}" 
                                 class="w-10 h-10 rounded-full mr-3" />
                            <div>
                                <div class="font-semibold">${ride.driver.fullName}</div>
                                <div class="text-sm text-slate-500">
                                    <i class="fas fa-star text-yellow-400"></i>
                                    ${ride.driver.rating ? ride.driver.rating.toFixed(1) : 'New'}
                                    ${ride.driver.reviewsCount ? `(${ride.driver.reviewsCount})` : ''}
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="ml-4">
                        <a href="/rides/${ride.id}" class="bg-primary text-white px-6 py-2 rounded-lg hover:bg-primary-dark inline-block">
                            View Details
                        </a>
                    </div>
                </div>
            </div>
        `).join('');
    }
    
    function displayPagination(currentPage, totalPages) {
        // Add pagination UI here if needed
    }
    
    // Auto-search if URL has parameters
    if (window.location.search) {
        const params = new URLSearchParams(window.location.search);
        document.querySelector('[name="origin"]').value = params.get('origin') || '';
        document.querySelector('[name="destination"]').value = params.get('destination') || '';
        document.querySelector('[name="departureDate"]').value = params.get('departureDate') || '';
        searchRides();
    }
</script>
}
```

---

## 2. CreateRide.cshtml

**Location**: `Views/Rides/Create.cshtml`

```cshtml
@{
    ViewData["Title"] = "Create Ride";
}

<div class="container mx-auto px-4 py-8 max-w-3xl">
    <h1 class="text-3xl font-bold mb-8">Publish a Ride</h1>

    <div class="bg-white rounded-lg shadow p-8">
        <form id="createRideForm" class="space-y-6">
            <!-- Route -->
            <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
                <div>
                    <label class="block text-sm font-medium mb-2">From</label>
                    <input type="text" name="origin" required 
                           class="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-primary" 
                           placeholder="City, State" />
                    <input type="text" name="originAddress" required 
                           class="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-primary mt-2" 
                           placeholder="Detailed pickup address" />
                </div>
                <div>
                    <label class="block text-sm font-medium mb-2">To</label>
                    <input type="text" name="destination" required 
                           class="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-primary" 
                           placeholder="City, State" />
                    <input type="text" name="destinationAddress" required 
                           class="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-primary mt-2" 
                           placeholder="Detailed dropoff address" />
                </div>
            </div>

            <!-- Date & Time -->
            <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
                <div>
                    <label class="block text-sm font-medium mb-2">Departure Time</label>
                    <input type="datetime-local" name="departureTime" required 
                           class="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-primary" />
                </div>
                <div>
                    <label class="block text-sm font-medium mb-2">Arrival Time</label>
                    <input type="datetime-local" name="arrivalTime" required 
                           class="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-primary" />
                </div>
            </div>

            <!-- Price & Seats -->
            <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
                <div>
                    <label class="block text-sm font-medium mb-2">Price per Seat</label>
                    <div class="relative">
                        <span class="absolute left-3 top-2.5 text-slate-400">$</span>
                        <input type="number" name="price" min="0" step="0.01" required 
                               class="w-full pl-8 pr-4 py-2 border rounded-lg focus:ring-2 focus:ring-primary" 
                               placeholder="0.00" />
                    </div>
                </div>
                <div>
                    <label class="block text-sm font-medium mb-2">Total Seats</label>
                    <input type="number" name="totalSeats" min="1" max="8" required 
                           class="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-primary" 
                           placeholder="1-8" />
                </div>
            </div>

            <!-- Description -->
            <div>
                <label class="block text-sm font-medium mb-2">Description</label>
                <textarea name="description" rows="4" 
                          class="w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-primary" 
                          placeholder="Add any additional information about your ride..."></textarea>
            </div>

            <!-- Preferences -->
            <div>
                <label class="block text-sm font-medium mb-3">Preferences</label>
                <div class="space-y-2">
                    <label class="flex items-center">
                        <input type="checkbox" name="instantBooking" class="mr-2 rounded" />
                        <span>Instant Booking (passengers can book without approval)</span>
                    </label>
                    <label class="flex items-center">
                        <input type="checkbox" name="smokingAllowed" class="mr-2 rounded" />
                        <span>Smoking Allowed</span>
                    </label>
                    <label class="flex items-center">
                        <input type="checkbox" name="petsAllowed" class="mr-2 rounded" />
                        <span>Pets Allowed</span>
                    </label>
                    <label class="flex items-center">
                        <input type="checkbox" name="luggageAllowed" class="mr-2 rounded" />
                        <span>Luggage Allowed</span>
                    </label>
                </div>
            </div>

            <!-- Error Message -->
            <div id="errorMessage" class="hidden bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg"></div>

            <!-- Submit -->
            <div class="flex gap-4">
                <button type="submit" id="submitBtn" 
                        class="flex-1 bg-primary text-white py-3 rounded-lg font-semibold hover:bg-primary-dark">
                    Publish Ride
                </button>
                <a href="/" class="px-8 py-3 border rounded-lg hover:bg-slate-50">Cancel</a>
            </div>
        </form>
    </div>
</div>

@section Scripts {
<script>
    document.getElementById('createRideForm').addEventListener('submit', async function(e) {
        e.preventDefault();
        
        const formData = new FormData(e.target);
        const data = {
            origin: formData.get('origin'),
            destination: formData.get('destination'),
            originAddress: formData.get('originAddress'),
            destinationAddress: formData.get('destinationAddress'),
            departureTime: formData.get('departureTime'),
            arrivalTime: formData.get('arrivalTime'),
            price: parseFloat(formData.get('price')),
            totalSeats: parseInt(formData.get('totalSeats')),
            description: formData.get('description') || '',
            instantBooking: formData.get('instantBooking') === 'on',
            smokingAllowed: formData.get('smokingAllowed') === 'on',
            petsAllowed: formData.get('petsAllowed') === 'on',
            luggageAllowed: formData.get('luggageAllowed') === 'on'
        };
        
        const submitBtn = document.getElementById('submitBtn');
        const errorMessage = document.getElementById('errorMessage');
        
        submitBtn.disabled = true;
        submitBtn.innerHTML = '<i class="fas fa-spinner fa-spin mr-2"></i>Publishing...';
        errorMessage.classList.add('hidden');
        
        try {
            const token = localStorage.getItem('token');
            const response = await fetch('/api/rides', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${token}`
                },
                body: JSON.stringify(data)
            });
            
            if (response.ok) {
                const result = await response.json();
                window.location.href = `/rides/${result.id}`;
            } else {
                const error = await response.json();
                errorMessage.textContent = error.message || 'Failed to create ride';
                errorMessage.classList.remove('hidden');
            }
        } catch (error) {
            errorMessage.textContent = 'An error occurred. Please try again.';
            errorMessage.classList.remove('hidden');
        } finally {
            submitBtn.disabled = false;
            submitBtn.textContent = 'Publish Ride';
        }
    });
</script>
}
```

---

## 3. Dashboard.cshtml

**Location**: `Views/Dashboard/Index.cshtml`

**Controller**: Create `DashboardController.cs`:
```csharp
[Authorize]
public class DashboardController : Controller
{
    [HttpGet("/dashboard")]
    public IActionResult Index() => View();
}
```

```cshtml
@{
    ViewData["Title"] = "Dashboard";
}

<div class="container mx-auto px-4 py-8">
    <h1 class="text-3xl font-bold mb-8">Dashboard</h1>

    <!-- Stats Cards -->
    <div class="grid grid-cols-1 md:grid-cols-4 gap-6 mb-8" id="statsContainer">
        <div class="bg-white rounded-lg shadow p-6">
            <div class="flex items-center justify-between">
                <div>
                    <p class="text-slate-500 text-sm">Rides Given</p>
                    <p class="text-3xl font-bold text-primary" id="ridesGiven">0</p>
                </div>
                <i class="fas fa-car text-4xl text-blue-100"></i>
            </div>
        </div>
        <div class="bg-white rounded-lg shadow p-6">
            <div class="flex items-center justify-between">
                <div>
                    <p class="text-slate-500 text-sm">Rides Taken</p>
                    <p class="text-3xl font-bold text-green-600" id="ridesTaken">0</p>
                </div>
                <i class="fas fa-users text-4xl text-green-100"></i>
            </div>
        </div>
        <div class="bg-white rounded-lg shadow p-6">
            <div class="flex items-center justify-between">
                <div>
                    <p class="text-slate-500 text-sm">Total Distance</p>
                    <p class="text-3xl font-bold text-purple-600" id="totalDistance">0</p>
                </div>
                <i class="fas fa-route text-4xl text-purple-100"></i>
            </div>
        </div>
        <div class="bg-white rounded-lg shadow p-6">
            <div class="flex items-center justify-between">
                <div>
                    <p class="text-slate-500 text-sm">Rating</p>
                    <p class="text-3xl font-bold text-yellow-600" id="rating">0.0</p>
                </div>
                <i class="fas fa-star text-4xl text-yellow-100"></i>
            </div>
        </div>
    </div>

    <!-- Pending Requests -->
    <div class="bg-white rounded-lg shadow p-6 mb-8">
        <h2 class="text-xl font-bold mb-4">Pending Booking Requests</h2>
        <div id="pendingRequests"></div>
    </div>

    <!-- Recent Rides -->
    <div class="bg-white rounded-lg shadow p-6">
        <h2 class="text-xl font-bold mb-4">Recent Rides</h2>
        <div id="recentRides"></div>
    </div>
</div>

@section Scripts {
<script>
    const token = localStorage.getItem('token');
    
    async function loadDashboard() {
        // Load user stats
        const statsResponse = await fetch('/api/auth/me', {
            headers: { 'Authorization': `Bearer ${token}` }
        });
        const user = await statsResponse.json();
        
        document.getElementById('ridesGiven').textContent = user.ridesGiven || 0;
        document.getElementById('ridesTaken').textContent = user.ridesTaken || 0;
        document.getElementById('totalDistance').textContent = (user.totalDistance || 0) + ' km';
        document.getElementById('rating').textContent = (user.rating || 0).toFixed(1);
        
        // Load pending requests
        const requestsResponse = await fetch('/api/bookings/pending', {
            headers: { 'Authorization': `Bearer ${token}` }
        });
        const requests = await requestsResponse.json();
        displayPendingRequests(requests);
        
        // Load recent rides
        const ridesResponse = await fetch('/api/rides/my-rides', {
            headers: { 'Authorization': `Bearer ${token}` }
        });
        const rides = await ridesResponse.json();
        displayRecentRides(rides.slice(0, 5));
    }
    
    function displayPendingRequests(requests) {
        const container = document.getElementById('pendingRequests');
        if (requests.length === 0) {
            container.innerHTML = '<p class="text-slate-500">No pending requests</p>';
            return;
        }
        container.innerHTML = requests.map(req => `
            <div class="border-b py-3 flex justify-between items-center">
                <div>
                    <p class="font-semibold">${req.passenger.fullName}</p>
                    <p class="text-sm text-slate-500">${req.seats} seat(s) for ${req.ride.origin} → ${req.ride.destination}</p>
                </div>
                <div class="space-x-2">
                    <button onclick="updateBooking(${req.id}, 'Accepted')" 
                            class="bg-green-600 text-white px-4 py-1 rounded hover:bg-green-700">
                        Accept
                    </button>
                    <button onclick="updateBooking(${req.id}, 'Declined')" 
                            class="bg-red-600 text-white px-4 py-1 rounded hover:bg-red-700">
                        Decline
                    </button>
                </div>
            </div>
        `).join('');
    }
    
    function displayRecentRides(rides) {
        const container = document.getElementById('recentRides');
        if (rides.length === 0) {
            container.innerHTML = '<p class="text-slate-500">No rides yet</p>';
            return;
        }
        container.innerHTML = rides.map(ride => `
            <div class="border-b py-3">
                <p class="font-semibold">${ride.origin} → ${ride.destination}</p>
                <p class="text-sm text-slate-500">${new Date(ride.departureTime).toLocaleDateString()}</p>
            </div>
        `).join('');
    }
    
    async function updateBooking(id, status) {
        await fetch(`/api/bookings/${id}/status`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({ status })
        });
        loadDashboard();
    }
    
    loadDashboard();
</script>
}
```

---

## Quick Tips

1. **Copy Template**: Copy one of the above templates
2. **Create File**: Create the .cshtml file in the appropriate Views folder
3. **Create Controller**: If needed, create the corresponding controller with route
4. **Test**: Run the app and navigate to the page
5. **Customize**: Adjust styling, add features as needed

All templates use:
- **Tailwind CSS** for styling (same as original)
- **Font Awesome** for icons
- **Fetch API** for backend calls
- **LocalStorage** for JWT tokens
- **Error handling** with user-friendly messages

---

## Controller Routes Summary

```csharp
// AccountController
[HttpGet("/login")] → Account/Login.cshtml
[HttpGet("/register")] → Account/Register.cshtml

// HomeController
[HttpGet("/")] → Home/Index.cshtml

// RidesViewController
[HttpGet("/search-rides")] → Rides/SearchRides.cshtml
[HttpGet("/create-ride")] → Rides/Create.cshtml
[HttpGet("/rides/{id}")] → Rides/Details.cshtml

// DashboardController
[HttpGet("/dashboard")] → Dashboard/Index.cshtml

// ProfileController
[HttpGet("/profile")] → Profile/Index.cshtml
[HttpGet("/edit-profile")] → Profile/Edit.cshtml

// BookingsController
[HttpGet("/my-rides")] → Bookings/MyRides.cshtml
[HttpGet("/my-requests")] → Bookings/MyRequests.cshtml
```

Use these templates as starting points and customize them based on your specific needs!
