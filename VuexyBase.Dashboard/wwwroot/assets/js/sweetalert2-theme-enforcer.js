/**
 * =================================================================================
 * SWEETALERT2 CUSTOM THEME ENFORCER - EMERGENCY FIX
 * =================================================================================
 * هذا الملف يضمن تطبيق التصميم المخصص على جميع نوافذ SweetAlert2
 * =================================================================================
 */

// تطبيق التصميم المخصص على جميع نوافذ SweetAlert2
document.addEventListener('DOMContentLoaded', function() {
    // مراقبة إنشاء نوافذ SweetAlert2 الجديدة
    const observer = new MutationObserver(function(mutations) {
        mutations.forEach(function(mutation) {
            mutation.addedNodes.forEach(function(node) {
                if (node.nodeType === 1) { // Element node
                    // البحث عن نوافذ SweetAlert2
                    const swalPopups = node.querySelectorAll ? node.querySelectorAll('.swal2-popup') : [];
                    if (node.classList && node.classList.contains('swal2-popup')) {
                        swalPopups.push(node);
                    }
                    
                    swalPopups.forEach(function(popup) {
                        // تطبيق الكلاس المخصص
                        popup.classList.add('swal2-custom-theme');
                        
                        // إضافة تأثيرات إضافية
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
                            confirmBtn.style.pointerEvents = 'auto';
                            confirmBtn.style.cursor = 'pointer';
                            confirmBtn.style.zIndex = '10000';
                            confirmBtn.style.position = 'relative';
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
                            cancelBtn.style.pointerEvents = 'auto';
                            cancelBtn.style.cursor = 'pointer';
                            cancelBtn.style.zIndex = '10000';
                            cancelBtn.style.position = 'relative';
                        }
                        
                        // تطبيق التصميم على الأيقونة
                        const icon = popup.querySelector('.swal2-icon');
                        if (icon) {
                            icon.style.width = '5rem';
                            icon.style.height = '5rem';
                            icon.style.margin = '0 auto 1.5rem';
                            icon.style.border = 'none';
                            icon.style.borderRadius = '50%';
                            icon.style.display = 'flex';
                            icon.style.alignItems = 'center';
                            icon.style.justifyContent = 'center';
                            icon.style.position = 'relative';
                            
                            // إضافة خلفية متدرجة للأيقونة
                            icon.style.background = 'linear-gradient(135deg, rgba(115, 103, 240, 0.1), rgba(115, 103, 240, 0.2))';
                            
                            const iconContent = icon.querySelector('.swal2-icon-content');
                            if (iconContent) {
                                iconContent.style.fontSize = '2.5rem';
                                iconContent.style.fontWeight = '700';
                                iconContent.style.position = 'relative';
                                iconContent.style.zIndex = '1';
                            }
                        }
                        
                        // تطبيق التصميم على خلفية الحاوية
                        const container = document.querySelector('.swal2-container');
                        if (container) {
                            container.style.backgroundColor = 'rgba(0, 0, 0, 0.4)';
                        }
                    });
                }
            });
        });
    });
    
    // بدء مراقبة التغييرات
    observer.observe(document.body, {
        childList: true,
        subtree: true
    });
    
    // تطبيق التصميم على النوافذ الموجودة بالفعل
    const existingPopups = document.querySelectorAll('.swal2-popup');
    existingPopups.forEach(function(popup) {
        popup.classList.add('swal2-custom-theme');
    });
});

// دالة مساعدة لتطبيق التصميم المخصص
function applyCustomSweetAlertTheme() {
    const popups = document.querySelectorAll('.swal2-popup');
    popups.forEach(function(popup) {
        popup.classList.add('swal2-custom-theme');
        
        // التأكد من عمل الأزرار
        const confirmBtn = popup.querySelector('.swal2-confirm');
        if (confirmBtn) {
            confirmBtn.style.pointerEvents = 'auto';
            confirmBtn.style.cursor = 'pointer';
            confirmBtn.style.zIndex = '10000';
        }
        
        const cancelBtn = popup.querySelector('.swal2-cancel');
        if (cancelBtn) {
            cancelBtn.style.pointerEvents = 'auto';
            cancelBtn.style.cursor = 'pointer';
            cancelBtn.style.zIndex = '10000';
        }
    });
}

// تطبيق التصميم عند تحميل الصفحة
window.addEventListener('load', applyCustomSweetAlertTheme);

// تطبيق التصميم عند تغيير الحجم
window.addEventListener('resize', applyCustomSweetAlertTheme);

