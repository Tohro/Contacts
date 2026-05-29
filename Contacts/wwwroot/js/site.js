// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener('DOMContentLoaded', function() {
    const contactForm = document.getElementById('contactForm');
    const modalLabel = document.getElementById('contactModalLabel');
    const contactIdInput = document.getElementById('contactId');
    
    // Reset form for create mode
    document.getElementById('addContactBtn')?.addEventListener('click', function() {
        modalLabel.textContent = 'Добавить контакт';
        contactIdInput.value = '';
        contactForm.reset();
        clearErrors();
    });
    
    // Load data for edit mode
    document.querySelectorAll('.edit-contact-btn').forEach(btn => {
        btn.addEventListener('click', function() {
            modalLabel.textContent = 'Редактировать контакт';
            contactIdInput.value = this.dataset.id;
            document.getElementById('name').value = this.dataset.name;
            document.getElementById('mobilePhone').value = this.dataset.phone;
            document.getElementById('jobTitle').value = this.dataset.job;
            document.getElementById('birthDate').value = this.dataset.birthdate;
            clearErrors();
        });
    });
    


    // Handle form submission
    if (contactForm) {
        contactForm.addEventListener('submit', async function(e) {
            e.preventDefault();
            
            if (!validateForm()) {
                return;
            }
            
            const formData = new FormData(contactForm);
            const token = formData.get('__RequestVerificationToken');
            const contactId = contactIdInput.value;
            
            const data = {
                id: contactId || null,
                name: formData.get('name'),
                mobilePhone: formData.get('mobilePhone'),
                jobTitle: formData.get('jobTitle'),
                birthDate: formData.get('birthDate')
            };
            
            const handler = contactId ? 'UpdateContact' : 'CreateContact';
            
            try {
                const response = await fetch(`?handler=${handler}`, {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': token
                    },
                    body: JSON.stringify(data)
                });
                
                if (response.ok) {
                    location.reload();
                } else {
                    alert('Ошибка при сохранении контакта');
                }
            } catch (error) {
                console.error('Error:', error);
                alert('Ошибка при сохранении контакта');
            }
        });
    }
    
    // Handle delete buttons
    document.querySelectorAll('.delete-contact-btn').forEach(btn => {
        btn.addEventListener('click', async function() {
            const contactId = this.dataset.id;
            const contactName = this.dataset.name;
            
            if (!confirm(`Удалить контакт "${contactName}"?`)) {
                return;
            }
            
            const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
            
            try {
                const response = await fetch('?handler=DeleteContact', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': token
                    },
                    body: JSON.stringify({ id: contactId })
                });
                
                if (response.ok) {
                    location.reload();
                } else {
                    alert('Ошибка при удалении контакта');
                }
            } catch (error) {
                console.error('Error:', error);
                alert('Ошибка при удалении контакта');
            }
        });
    });
});

    // Validation functions
    function showError(fieldId, message) {
        const field = document.getElementById(fieldId);
        field.classList.add('is-invalid');
        
        let errorDiv = field.parentNode.querySelector('.invalid-feedback');
        if (!errorDiv) {
            errorDiv = document.createElement('div');
            errorDiv.className = 'invalid-feedback';
            field.parentNode.appendChild(errorDiv);
        }
        errorDiv.textContent = message;
    }

    function clearErrors() {
        document.querySelectorAll('.is-invalid').forEach(el => {
            el.classList.remove('is-invalid');
        });
        document.querySelectorAll('.invalid-feedback').forEach(el => {
            el.textContent = '';
        });
    }

    function validateForm() {
        clearErrors();
        
        const name = document.getElementById('name').value.trim();
        const phone = document.getElementById('mobilePhone').value.trim();
        const jobTitle = document.getElementById('jobTitle').value.trim();
        const birthDate = document.getElementById('birthDate').value;
        
        let isValid = true;
        
        // Name validation: minimum 2 characters
        if (name.length < 2) {
            showError('name', 'Имя должно содержать минимум 2 символа');
            isValid = false;
        }
        
        // Phone validation: pattern
        const phoneRegex = /^\+?[0-9\-\s()]{10,20}$/;
        if (!phoneRegex.test(phone)) {
            showError('mobilePhone', 'Некорректный формат телефона (10-20 цифр, можно использовать +, -, пробелы, скобки)');
            isValid = false;
        }
        
        // Job title validation: not empty
        if (jobTitle.length < 2) {
            showError('jobTitle', 'Должность должна содержать минимум 2 символа');
            isValid = false;
        }
        
        // Birth date validation: not in future
        if (birthDate) {
            const birth = new Date(birthDate);
            const today = new Date();
            today.setHours(0, 0, 0, 0);
            
            if (birth > today) {
                showError('birthDate', 'Дата рождения не может быть в будущем');
                isValid = false;
            }
        } else {
            showError('birthDate', 'Дата рождения обязательна');
            isValid = false;
        }
        
        return isValid;
    }
