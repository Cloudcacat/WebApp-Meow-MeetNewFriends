document.getElementById('btn_next').addEventListener('click', function(e) {
    e.preventDefault(); 
    let isValid = true;

    function checkEmpty(inputId, starId) {
        const inputEl = document.getElementById(inputId);
        
        if (inputEl.value.trim() === '') {
            inputEl.classList.add('error_border');
            isValid = false; 
        } else {
            inputEl.classList.remove('error_border'); 
        }
    }

    checkEmpty('activity_name', 'star_activity_name');
    checkEmpty('activity_date', 'star_date');
    checkEmpty('group_size', 'star_group_size');
    checkEmpty('place', 'star_place');
    checkEmpty('signup_deadline', 'star_deadline');

    const activityDateInput = document.getElementById('activity_date').value;
    const deadlineInput = document.getElementById('signup_deadline').value;

    if (activityDateInput || deadlineInput) {
        const actDate = new Date(activityDateInput);
        const closeDate = new Date(deadlineInput);
        const today = new Date();
        today.setHours(0, 0, 0, 0);
        if (actDate < today) {
            alert('The activity date cannot be in the past.');
            document.getElementById('activity_date').classList.add('error_border');
            isValid = false;}
        else if (closeDate > actDate) {
            alert('The sign-up deadline cannot be after the activity date.');
            document.getElementById('signup_deadline').classList.add('error_border');
            isValid = false;
        }
    }


const qCheck = document.getElementById('q_check');
    const qTextArea = document.querySelector('textarea[name="QuestionText"]');

    if (qCheck.checked) {
       
        if (qTextArea.value.trim() === '') {
            alert('Please enter a question for the applicants.');
            qTextArea.classList.add('error_border');
            isValid = false;
        } else {
          
            qTextArea.classList.remove('error_border');
        }
    } else {

        qTextArea.classList.remove('error_border');
    }
    
    if (!isValid) {
        alert('Please fill in all required fields.');
    } else {

        document.getElementById('activity_form').submit();
    }
});