document.addEventListener('DOMContentLoaded', functio())
{
    const registrationForm = document.getElementById('registrationForm');
    if (registrationForm) {
        registrationForm.addEventListener('submit', function (e){
            let valid = true;
            const requiredInputs = this.querySelectorAll('input[required], select[required], textarea[required]');

            requiredInputs.forEach(input => {
                if (!input.valid.trim()) {
                    valid = false;
                    input.classList.add('is-invalid');
                }
            })
        }
    }
}