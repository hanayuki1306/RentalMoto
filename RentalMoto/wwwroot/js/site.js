// Thong bao loi jQuery Validation tieng Viet & format o nhap tien VND
(function () {
    if (window.jQuery && $.validator) {
        $.extend($.validator.messages, {
            required: 'Trường này không được để trống.',
            number: 'Vui lòng nhập một số hợp lệ.',
            digits: 'Vui lòng chỉ nhập chữ số.',
            email: 'Vui lòng nhập địa chỉ email hợp lệ.',
            maxlength: $.validator.format('Vui lòng nhập tối đa {0} ký tự.'),
            minlength: $.validator.format('Vui lòng nhập ít nhất {0} ký tự.'),
            range: $.validator.format('Vui lòng nhập giá trị từ {0} đến {1}.'),
            max: $.validator.format('Giá trị tối đa là {0}.'),
            min: $.validator.format('Giá trị tối thiểu là {0}.')
        });
    }

    function formatDigitsWithCommas(digits) {
        if (!digits) return '';
        const normalized = digits.replace(/^0+(?=\d)/, '');
        return normalized.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    }

    function initMoneyInputs() {
        document.querySelectorAll('.js-money-input').forEach(function (displayInput) {
            const targetSelector = displayInput.getAttribute('data-target');
            const previewSelector = displayInput.getAttribute('data-preview');
            const errorSelector = displayInput.getAttribute('data-error');
            const isRequired = displayInput.getAttribute('data-required') === 'true';
            const requiredMsg = displayInput.getAttribute('data-required-msg') || 'Vui lòng nhập số tiền hợp lệ.';
            const minVal = parseInt(displayInput.getAttribute('data-min') || '', 10);
            const maxVal = parseInt(displayInput.getAttribute('data-max') || '', 10);
            const maxMsg = displayInput.getAttribute('data-max-msg') || '';
            const stepVal = parseInt(displayInput.getAttribute('data-step') || '', 10);

            const hiddenInput = targetSelector ? document.querySelector(targetSelector) : null;
            const previewEl = previewSelector ? document.querySelector(previewSelector) : null;
            const errorEl = errorSelector ? document.querySelector(errorSelector) : null;

            function validateAmount(rawStr) {
                if (!rawStr) {
                    if (isRequired) return requiredMsg;
                    return '';
                }
                const num = parseInt(rawStr, 10);
                if (isNaN(num)) return 'Vui lòng nhập số tiền hợp lệ.';
                if (!isNaN(minVal) && num < minVal) {
                    return `Số tiền tối thiểu là ${formatDigitsWithCommas(String(minVal))} VND (VD: 3,000, 5,000, 55,000).`;
                }
                if (!isNaN(maxVal) && maxVal > 0 && num > maxVal) {
                    return maxMsg || `Số tiền không được vượt quá ${formatDigitsWithCommas(String(maxVal))} VND.`;
                }
                if (!isNaN(stepVal) && stepVal > 0 && num % stepVal !== 0) {
                    return `Số tiền phải là đơn vị hàng nghìn (chia hết cho ${formatDigitsWithCommas(String(stepVal))} VND, VD: 3,000, 5,000, 55,000).`;
                }
                return '';
            }

            function syncFromRaw(rawDigits) {
                const limited = rawDigits.slice(0, 10); // toi da 9,999,999,999 VND
                const normalized = limited ? limited.replace(/^0+(?=\d)/, '') : '';
                const formatted = formatDigitsWithCommas(normalized);

                displayInput.value = formatted;
                if (hiddenInput) {
                    hiddenInput.value = normalized;
                }
                if (previewEl) {
                    previewEl.textContent = formatted ? `${formatted} VND` : '';
                }
                if (errorEl) {
                    const errMsg = normalized ? validateAmount(normalized) : '';
                    if (!errMsg) {
                        errorEl.textContent = '';
                        displayInput.classList.remove('is-invalid');
                    }
                }
            }

            // Khoi tao gia tri ban dau neu co san tu model
            if (hiddenInput && hiddenInput.value) {
                const initialDigits = hiddenInput.value.split('.')[0].replace(/\D/g, '');
                syncFromRaw(initialDigits);
            }

            // Chan nhap ky tu khong phai chu so ngay tu keydown
            displayInput.addEventListener('keydown', function (e) {
                if (e.ctrlKey || e.metaKey) return;
                const allowedKeys = [
                    'Backspace', 'Delete', 'Tab', 'Escape', 'Enter',
                    'ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', 'Home', 'End'
                ];
                if (allowedKeys.indexOf(e.key) !== -1) return;
                if (!/^[0-9]$/.test(e.key)) {
                    e.preventDefault();
                }
            });

            // Loc va format lai khi go hoac dan (paste)
            displayInput.addEventListener('input', function () {
                const digitsOnly = displayInput.value.replace(/\D/g, '');
                syncFromRaw(digitsOnly);
            });

            displayInput.addEventListener('blur', function () {
                const rawVal = hiddenInput ? hiddenInput.value.trim() : displayInput.value.replace(/\D/g, '');
                if (!rawVal) return;
                const errMsg = validateAmount(rawVal);
                if (errorEl) {
                    errorEl.textContent = errMsg;
                }
                displayInput.classList.toggle('is-invalid', Boolean(errMsg));
            });

            displayInput.addEventListener('paste', function (e) {
                e.preventDefault();
                const pasted = (e.clipboardData || window.clipboardData).getData('text') || '';
                const digitsOnly = pasted.replace(/\D/g, '');
                syncFromRaw(digitsOnly);
            });

            const form = displayInput.closest('form');
            if (form) {
                form.addEventListener('submit', function (e) {
                    const rawVal = hiddenInput ? hiddenInput.value.trim() : displayInput.value.replace(/\D/g, '');
                    const errMsg = validateAmount(rawVal);
                    if (errMsg) {
                        e.preventDefault();
                        if (errorEl) {
                            errorEl.textContent = errMsg;
                        }
                        displayInput.classList.add('is-invalid');
                        displayInput.focus();
                    }
                });
            }
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initMoneyInputs);
    } else {
        initMoneyInputs();
    }
})();
