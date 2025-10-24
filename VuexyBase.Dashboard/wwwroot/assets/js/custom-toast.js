/**
 * =================================================================================
 * CUSTOM TOAST SYSTEM - نظام التوستر المخصص الموحد للمشروع
 * =================================================================================
 */

class CustomToast {
    constructor() {
        this.toasts = [];
        this.maxToasts = 5; // الحد الأقصى للتوسترات المعروضة
        this.defaultDuration = 3000; // مدة العرض الافتراضية بالميلي ثانية
        this.direction = this.detectDirection(); // اكتشاف اتجاه اللغة
        this.init();
    }

    init() {
        // إنشاء حاوية التوسترات إذا لم تكن موجودة
        if (!document.getElementById('custom-toast-container')) {
            const container = document.createElement('div');
            container.id = 'custom-toast-container';
            
            // تحديد الموضع حسب الاتجاه
            const position = this.direction === 'rtl' ? 'left: 20px; right: auto;' : 'right: 20px; left: auto;';
            
            container.style.cssText = `
                position: fixed;
                top: 20px;
                ${position}
                z-index: 1080;
                pointer-events: none;
            `;
            document.body.appendChild(container);
        }
    }

    /**
     * اكتشاف اتجاه اللغة
     */
    detectDirection() {
        // التحقق من سمة dir في HTML
        const htmlDir = document.documentElement.getAttribute('dir');
        if (htmlDir) {
            return htmlDir.toLowerCase();
        }
        
        // التحقق من سمة dir في body
        const bodyDir = document.body.getAttribute('dir');
        if (bodyDir) {
            return bodyDir.toLowerCase();
        }
        
        // التحقق من CSS direction
        const computedStyle = window.getComputedStyle(document.documentElement);
        const cssDirection = computedStyle.direction;
        if (cssDirection) {
            return cssDirection.toLowerCase();
        }
        
        // التحقق من اللغة
        const lang = document.documentElement.lang || navigator.language;
        if (lang && lang.toLowerCase().startsWith('ar')) {
            return 'rtl';
        }
        
        // افتراضي: LTR
        return 'ltr';
    }

    /**
     * عرض رسالة نجاح
     * @param {string} message - الرسالة
     * @param {string} title - العنوان (اختياري)
     * @param {number} duration - مدة العرض (اختياري)
     */
    success(message, title = 'نجح', duration = this.defaultDuration) {
        return this.show(message, 'success', title, duration);
    }

    /**
     * عرض رسالة خطأ
     * @param {string} message - الرسالة
     * @param {string} title - العنوان (اختياري)
     * @param {number} duration - مدة العرض (اختياري)
     */
    error(message, title = 'خطأ', duration = this.defaultDuration) {
        return this.show(message, 'error', title, duration);
    }

    /**
     * عرض رسالة تحذير
     * @param {string} message - الرسالة
     * @param {string} title - العنوان (اختياري)
     * @param {number} duration - مدة العرض (اختياري)
     */
    warning(message, title = 'تحذير', duration = this.defaultDuration) {
        return this.show(message, 'warning', title, duration);
    }

    /**
     * عرض رسالة معلومات
     * @param {string} message - الرسالة
     * @param {string} title - العنوان (اختياري)
     * @param {number} duration - مدة العرض (اختياري)
     */
    info(message, title = 'معلومات', duration = this.defaultDuration) {
        return this.show(message, 'info', title, duration);
    }

    /**
     * عرض التوستر
     * @param {string} message - الرسالة
     * @param {string} type - نوع التوستر (success, error, warning, info)
     * @param {string} title - العنوان
     * @param {number} duration - مدة العرض
     */
    show(message, type = 'info', title = 'رسالة', duration = this.defaultDuration) {
        // إزالة التوسترات الزائدة
        this.removeExcessToasts();

        const toastId = 'toast-' + Date.now() + '-' + Math.random().toString(36).substr(2, 9);
        const toast = this.createToastElement(toastId, message, type, title);
        
        // إضافة التوستر إلى الحاوية
        const container = document.getElementById('custom-toast-container');
        container.appendChild(toast);
        
        // إضافة التوستر إلى القائمة
        this.toasts.push({
            id: toastId,
            element: toast,
            timer: null
        });

        // إظهار التوستر مع تأثير
        this.showToast(toast);

        // إعداد الإغلاق التلقائي
        if (duration > 0) {
            const timer = setTimeout(() => {
                this.hide(toastId);
            }, duration);
            
            // حفظ المؤقت للتوستر
            const toastObj = this.toasts.find(t => t.id === toastId);
            if (toastObj) {
                toastObj.timer = timer;
            }
        }

        return toastId;
    }

    /**
     * إنشاء عنصر التوستر
     */
    createToastElement(id, message, type, title) {
        const toast = document.createElement('div');
        toast.id = id;
        toast.className = `custom-toast ${type} ${this.direction}`;
        toast.style.pointerEvents = 'auto';

        // الأيقونات حسب النوع
        const icons = {
            success: 'ti ti-check-circle',
            error: 'ti ti-x-circle',
            warning: 'ti ti-alert-triangle',
            info: 'ti ti-info-circle'
        };

        // العناوين حسب النوع
        const titles = {
            success: 'نجح',
            error: 'خطأ',
            warning: 'تحذير',
            info: 'معلومات'
        };

        toast.innerHTML = `
            <div class="custom-toast-header">
                <i class="${icons[type] || icons.info}"></i>
                <span class="toast-title">${title || titles[type]}</span>
                <span class="toast-time">الآن</span>
                <button type="button" class="btn-close" onclick="customToast.hide('${id}')" aria-label="إغلاق">
                    <i class="ti ti-x"></i>
                </button>
            </div>
            <div class="custom-toast-body">
                ${message}
            </div>
            <div class="progress-bar"></div>
        `;

        return toast;
    }

    /**
     * إظهار التوستر مع تأثير
     */
    showToast(toast) {
        // إعادة حساب المواضع
        this.repositionToasts();
        
        // إظهار التوستر مع الاتجاه الصحيح
        setTimeout(() => {
            toast.style.opacity = '1';
            if (this.direction === 'rtl') {
                toast.style.transform = 'translateX(0)';
            } else {
                toast.style.transform = 'translateX(0)';
            }
        }, 10);
    }

    /**
     * إخفاء التوستر
     * @param {string} toastId - معرف التوستر
     */
    hide(toastId) {
        const toastObj = this.toasts.find(t => t.id === toastId);
        if (!toastObj) return;

        const toast = toastObj.element;
        
        // إضافة تأثير الإغلاق مع الاتجاه الصحيح
        toast.classList.add('closing', this.direction);
        
        // إزالة التوستر بعد انتهاء التأثير
        setTimeout(() => {
            if (toast.parentNode) {
                toast.parentNode.removeChild(toast);
            }
            
            // إزالة التوستر من القائمة
            this.toasts = this.toasts.filter(t => t.id !== toastId);
            
            // إعادة ترتيب التوسترات المتبقية
            this.repositionToasts();
        }, 300);
    }

    /**
     * إزالة التوسترات الزائدة
     */
    removeExcessToasts() {
        while (this.toasts.length >= this.maxToasts) {
            const oldestToast = this.toasts.shift();
            this.hide(oldestToast.id);
        }
    }

    /**
     * إعادة ترتيب التوسترات
     */
    repositionToasts() {
        this.toasts.forEach((toastObj, index) => {
            const toast = toastObj.element;
            const offset = index * 10; // مسافة بين التوسترات
            toast.style.top = `${offset}px`;
            
            // تطبيق التحويل حسب الاتجاه
            if (this.direction === 'rtl') {
                toast.style.transform = 'translateX(0)';
            } else {
                toast.style.transform = 'translateX(0)';
            }
        });
    }

    /**
     * إخفاء جميع التوسترات
     */
    hideAll() {
        this.toasts.forEach(toastObj => {
            this.hide(toastObj.id);
        });
    }

    /**
     * إخفاء التوسترات من نوع معين
     * @param {string} type - نوع التوسترات المراد إخفاؤها
     */
    hideByType(type) {
        this.toasts
            .filter(toastObj => toastObj.element.classList.contains(type))
            .forEach(toastObj => {
                this.hide(toastObj.id);
            });
    }
}

// إنشاء مثيل عام للتوستر
window.customToast = new CustomToast();

// دعم التوافق مع toastr القديم
window.toastr = {
    success: (message, title, options) => {
        const duration = options?.timeOut || 3000;
        return customToast.success(message, title, duration);
    },
    error: (message, title, options) => {
        const duration = options?.timeOut || 3000;
        return customToast.error(message, title, duration);
    },
    warning: (message, title, options) => {
        const duration = options?.timeOut || 3000;
        return customToast.warning(message, title, duration);
    },
    info: (message, title, options) => {
        const duration = options?.timeOut || 3000;
        return customToast.info(message, title, duration);
    }
};

// تصدير للاستخدام في الوحدات
if (typeof module !== 'undefined' && module.exports) {
    module.exports = CustomToast;
}
