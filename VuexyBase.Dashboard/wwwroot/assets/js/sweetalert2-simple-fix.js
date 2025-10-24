/**
 * =================================================================================
 * SWEETALERT2 SIMPLE FIX - MINIMAL INTERFERENCE
 * =================================================================================
 * حل بسيط لا يتداخل مع وظائف SweetAlert2 الأصلية
 * =================================================================================
 */

// تطبيق التصميم فقط دون التداخل مع الوظائف
document.addEventListener('DOMContentLoaded', function() {
    // مراقبة إنشاء نوافذ SweetAlert2
    const observer = new MutationObserver(function(mutations) {
        mutations.forEach(function(mutation) {
            mutation.addedNodes.forEach(function(node) {
                if (node.nodeType === 1 && node.classList && node.classList.contains('swal2-popup')) {
                    // تطبيق التصميم فقط
                    applyCustomStyling(node);
                }
            });
        });
    });
    
    // بدء المراقبة
    observer.observe(document.body, {
        childList: true,
        subtree: true
    });
});

// دالة تطبيق التصميم فقط
function applyCustomStyling(popup) {
    // تطبيق التصميم على النافذة
    popup.style.background = 'rgba(255, 255, 255, 0.95)';
    popup.style.backdropFilter = 'blur(20px)';
    popup.style.webkitBackdropFilter = 'blur(20px)';
    popup.style.borderRadius = '1.5rem';
    popup.style.boxShadow = '0 16px 64px rgba(0, 0, 0, 0.12)';
    popup.style.fontFamily = "'Public Sans', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif";
    
    // تطبيق التصميم على العنوان
    const title = popup.querySelector('.swal2-title');
    if (title) {
        title.style.color = '#2b2c40';
        title.style.fontSize = '1.5rem';
        title.style.fontWeight = '600';
    }
    
    // تطبيق التصميم على المحتوى
    const content = popup.querySelector('.swal2-html-container');
    if (content) {
        content.style.color = '#5d596c';
        content.style.fontSize = '1rem';
        content.style.lineHeight = '1.6';
    }
    
    // تطبيق التصميم على الأيقونة
    const icon = popup.querySelector('.swal2-icon');
    if (icon) {
        icon.style.width = '5rem';
        icon.style.height = '5rem';
        icon.style.margin = '0 auto 2rem';
        icon.style.border = 'none';
        icon.style.borderRadius = '50%';
        icon.style.display = 'flex';
        icon.style.alignItems = 'center';
        icon.style.justifyContent = 'center';
        icon.style.position = 'relative';
        icon.style.background = 'linear-gradient(135deg, rgba(115, 103, 240, 0.1), rgba(115, 103, 240, 0.2))';
        
        const iconContent = icon.querySelector('.swal2-icon-content');
        if (iconContent) {
            iconContent.style.fontSize = '2.5rem';
            iconContent.style.fontWeight = '700';
            iconContent.style.position = 'relative';
            iconContent.style.zIndex = '1';
        }
    }
    
    // تطبيق التصميم على الأزرار
    const confirmBtn = popup.querySelector('.swal2-confirm');
    if (confirmBtn) {
        confirmBtn.style.background = 'linear-gradient(135deg, #7367f0, #5a4fcf)';
        confirmBtn.style.color = 'white';
        confirmBtn.style.borderRadius = '0.75rem';
        confirmBtn.style.padding = '0.75rem 1.5rem';
        confirmBtn.style.fontWeight = '500';
        confirmBtn.style.border = 'none';
        confirmBtn.style.boxShadow = '0 2px 8px rgba(115, 103, 240, 0.3)';
        confirmBtn.style.transition = 'all 0.25s ease';
    }
    
    const cancelBtn = popup.querySelector('.swal2-cancel');
    if (cancelBtn) {
        cancelBtn.style.background = 'transparent';
        cancelBtn.style.color = '#5d596c';
        cancelBtn.style.border = '1px solid #d8d6de';
        cancelBtn.style.borderRadius = '0.75rem';
        cancelBtn.style.padding = '0.75rem 1.5rem';
        cancelBtn.style.fontWeight = '500';
        cancelBtn.style.transition = 'all 0.25s ease';
    }
    
    // تطبيق التصميم على خلفية الحاوية
    const container = document.querySelector('.swal2-container');
    if (container) {
        container.style.backgroundColor = 'rgba(0, 0, 0, 0.4)';
    }
}

