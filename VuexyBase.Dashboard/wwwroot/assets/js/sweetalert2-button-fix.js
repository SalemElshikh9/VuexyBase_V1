/**
 * =================================================================================
 * SWEETALERT2 BUTTON FIX - SIMPLE JAVASCRIPT SOLUTION
 * =================================================================================
 * حل بسيط لمشكلة عدم عمل أزرار SweetAlert2
 * =================================================================================
 */

// إصلاح مشكلة الأزرار عند تحميل الصفحة
document.addEventListener('DOMContentLoaded', function() {
    fixSweetAlertButtons();
});

// إصلاح مشكلة الأزرار عند إنشاء نوافذ جديدة
const originalSwalFire = window.Swal.fire;
window.Swal.fire = function(...args) {
    const result = originalSwalFire.apply(this, args);
    
    // إصلاح الأزرار بعد إنشاء النافذة
    setTimeout(() => {
        fixSweetAlertButtons();
    }, 100);
    
    return result;
};

// دالة إصلاح الأزرار
function fixSweetAlertButtons() {
    // البحث عن جميع الأزرار في نوافذ SweetAlert2
    const buttons = document.querySelectorAll('.swal2-popup .swal2-styled');
    
    buttons.forEach(function(button) {
        // إصلاح خصائص الأزرار
        button.style.pointerEvents = 'auto';
        button.style.cursor = 'pointer';
        button.style.zIndex = '999999';
        button.style.position = 'relative';
        button.style.userSelect = 'none';
        
        // إزالة أي خصائص قد تمنع النقر
        button.removeAttribute('disabled');
        button.disabled = false;
        
        // إزالة أي event listeners مخصصة قد تتداخل
        button.onclick = null;
        
        // التأكد من أن الزر يعمل مع SweetAlert2 الأصلي
        if (button.classList.contains('swal2-confirm')) {
            button.addEventListener('click', function(e) {
                // السماح لـ SweetAlert2 بالتعامل مع النقر
            }, true);
        }
        
        if (button.classList.contains('swal2-cancel')) {
            button.addEventListener('click', function(e) {
                // السماح لـ SweetAlert2 بالتعامل مع النقر
            }, true);
        }
    });
    
    // إصلاح حاوية الأزرار
    const actionsContainer = document.querySelector('.swal2-popup .swal2-actions');
    if (actionsContainer) {
        actionsContainer.style.pointerEvents = 'auto';
        actionsContainer.style.zIndex = '999999';
        actionsContainer.style.position = 'relative';
    }
    
    // إصلاح النافذة نفسها
    const popup = document.querySelector('.swal2-popup');
    if (popup) {
        popup.style.pointerEvents = 'auto';
    }
}

// مراقبة التغييرات في DOM لإصلاح الأزرار الجديدة
const observer = new MutationObserver(function(mutations) {
    mutations.forEach(function(mutation) {
        mutation.addedNodes.forEach(function(node) {
            if (node.nodeType === 1) { // Element node
                if (node.classList && node.classList.contains('swal2-popup')) {
                    setTimeout(() => {
                        fixSweetAlertButtons();
                    }, 50);
                }
            }
        });
    });
});

// بدء مراقبة التغييرات
observer.observe(document.body, {
    childList: true,
    subtree: true
});

