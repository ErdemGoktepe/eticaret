// ========== E-TİCARET SİTESİ JAVASCRIPT FONKSİYONLARI ==========

// Sayfa yüklendiğinde çalışacak fonksiyonlar
document.addEventListener('DOMContentLoaded', function () {
    
    // Navbar scroll efekti
    initNavbarScroll();
    
    // Sepet sayısını güncelle
    updateCartBadge();
    
    // Tooltipleri aktifleştir
    initTooltips();
});

// ========== NAVBAR SCROLL EFEKTİ ==========
function initNavbarScroll() {
    const navbar = document.querySelector('.navbar');
    
    if (navbar) {
        window.addEventListener('scroll', function () {
            if (window.scrollY > 50) {
                navbar.classList.add('shadow');
            } else {
                navbar.classList.remove('shadow');
            }
        });
    }
}

// ========== SEPET İŞLEMLERİ ==========
function updateCartBadge() {
    const badge = document.querySelector('.cart-badge');
    // Session'dan sepet sayısını al (AJAX ile yapılacak)
    // Şimdilik statik değer
    if (badge) {
        const cartCount = sessionStorage.getItem('cartCount') || 0;
        badge.textContent = cartCount;
        
        if (cartCount > 0) {
            badge.style.display = 'inline-block';
        } else {
            badge.style.display = 'inline-block'; // Her zaman göster
        }
    }
}

// Sepete ürün ekle
function addToCart(productId, quantity = 1) {
    // AJAX isteği yapılacak
    console.log('Sepete ekleniyor: Ürün ID=' + productId + ', Miktar=' + quantity);
    
    // Session'daki sepet sayısını güncelle
    let cartCount = parseInt(sessionStorage.getItem('cartCount') || 0);
    cartCount += quantity;
    sessionStorage.setItem('cartCount', cartCount);
    
    // Badge'i güncelle
    updateCartBadge();
    
    // Kullanıcıya bildirim göster
    showNotification('Ürün sepete eklendi!', 'success');
}

// ========== BİLDİRİMLER ==========
function showNotification(message, type = 'info') {
    // Bootstrap toast kullanarak bildirim göster
    const toastContainer = document.getElementById('toast-container');
    
    if (!toastContainer) {
        // Toast container yoksa oluştur
        const container = document.createElement('div');
        container.id = 'toast-container';
        container.className = 'toast-container position-fixed bottom-0 end-0 p-3';
        container.style.zIndex = '1100';
        document.body.appendChild(container);
    }
    
    const toastId = 'toast-' + Date.now();
    const bgClass = type === 'success' ? 'bg-success' : 
                    type === 'error' ? 'bg-danger' : 
                    type === 'warning' ? 'bg-warning' : 'bg-info';
    
    const toastHtml = `
        <div id="${toastId}" class="toast ${bgClass} text-white" role="alert">
            <div class="toast-header ${bgClass} text-white">
                <strong class="me-auto">E-Ticaret</strong>
                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="toast"></button>
            </div>
            <div class="toast-body">
                ${message}
            </div>
        </div>
    `;
    
    document.getElementById('toast-container').insertAdjacentHTML('beforeend', toastHtml);
    
    const toastElement = document.getElementById(toastId);
    const toast = new bootstrap.Toast(toastElement, { delay: 3000 });
    toast.show();
    
    // Toast kapandığında DOM'dan kaldır
    toastElement.addEventListener('hidden.bs.toast', function () {
        toastElement.remove();
    });
}

// ========== TOOLTIPS ==========
function initTooltips() {
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
}

// ========== YARDIMCI FONKSİYONLAR ==========
function formatPrice(price) {
    return new Intl.NumberFormat('tr-TR', {
        style: 'currency',
        currency: 'TRY'
    }).format(price);
}

// Smooth scroll
function scrollToElement(elementId) {
    const element = document.getElementById(elementId);
    if (element) {
        element.scrollIntoView({ behavior: 'smooth' });
    }
}