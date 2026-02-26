const qCheck = document.getElementById('q_check');
const qContainer = document.getElementById('questions_container');
const qList = document.getElementById('questions_list');
const btnAddQ = document.getElementById('btn_add_question');

if (qCheck) {
    qCheck.addEventListener('change', function() {
        qContainer.style.display = this.checked ? 'block' : 'none';
    });
}

if (btnAddQ) {
    btnAddQ.addEventListener('click', function() {
        
        const currentQuestions = qList.querySelectorAll('.question_item').length;
        
        if (currentQuestions < 5) {
            const newDiv = document.createElement('div');
            newDiv.className = 'question_item';
          
            newDiv.style.cssText = 'display: flex; gap: 10px; margin-bottom: 10px; align-items: center;';
            
            newDiv.innerHTML = `
                <button type="button" class="btn_remove_q" style="background: #6C4ED9; color: white; border: none; border-radius: 50%; width: 25px; height: 25px; cursor: pointer; font-weight: bold; flex-shrink: 0;">-</button>
                <input type="text" name="QuestionTexts" class="form_control q_input" placeholder="Add Question">
            `;
            
            qList.appendChild(newDiv);
            
            newDiv.querySelector('.btn_remove_q').addEventListener('click', function() {
                newDiv.remove();
                btnAddQ.style.display = 'block';
            });

            
            if (qList.querySelectorAll('.question_item').length === 5) {
                btnAddQ.style.display = 'none'; 
            }
        }
    });
}

document.getElementById('btn_next').addEventListener('click', function(e) {
    e.preventDefault(); 
    let isValid = true;

    function checkEmpty(inputId, starId) {
        const inputEl = document.getElementById(inputId);
        if (!inputEl) return;
        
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
            isValid = false;
        } else if (closeDate > actDate) {
            alert('The sign-up deadline cannot be after the activity date.');
            document.getElementById('signup_deadline').classList.add('error_border');
            isValid = false;
        }
    }

// 🚀 ระบบเช็คคำถามแบบใหม่ (ดึงช่อง .q_input ทั้งหมดที่เปิดอยู่มาเช็ค)
    if (qCheck && qCheck.checked) {
        const qInputs = document.querySelectorAll('.q_input');
        
        qInputs.forEach(input => {

            if (input.value.trim() === '') {
                input.classList.add('error_border');
                isValid = false; // เตือนขอบแดงและไม่ให้ผ่าน (ถ้าไม่อยากบังคับเลย ให้ลบบรรทัด isValid = false ทิ้งครับ)
            } else {
                input.classList.remove('error_border');
            }
        });
    }

    if (!isValid) {
     
        console.log("Validation failed.");
    } else {
        document.getElementById('activity_form').submit();
    }
});