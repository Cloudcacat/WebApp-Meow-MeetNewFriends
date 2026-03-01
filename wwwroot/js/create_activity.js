const qCheck = document.getElementById('q_check');
const qContainer = document.getElementById('questions_container');
const qList = document.getElementById('questions_list');
const btnAddQ = document.getElementById('btn_add_question');
const ageCheck = document.getElementById('age_check');
const ageContainer = document.getElementById('age_input_container');
const ageInput = document.getElementById('min_age_input');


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


if (ageCheck) {
    ageCheck.addEventListener('change', function() {
        if (this.checked) {
            ageContainer.style.display = 'block';
            ageInput.value = 18; 
        } else {
            ageContainer.style.display = 'none';
            ageInput.value = 0; 
        }
    });
}


document.getElementById('btn_next').addEventListener('click', function(e) {
    e.preventDefault(); 
    let isValid = true;

    console.log("--- 🚀 เริ่มเช็คข้อมูล Form ---");

    function checkEmpty(inputId, starId) {
        const inputEl = document.getElementById(inputId);
        if (!inputEl) {
            console.log(`⚠️ หาช่องกรอกไม่เจอ: ID = ${inputId}`);
            return;
        }
        
        if (inputEl.value.trim() === '') {
            inputEl.classList.add('error_border');
            isValid = false; 
            console.log(`❌ ไม่ผ่าน: ช่อง [${inputId}] ปล่อยว่างไว้`);
        } else {
            inputEl.classList.remove('error_border'); 
            console.log(`✅ ผ่าน: ช่อง [${inputId}] มีข้อมูลคือ "${inputEl.value}"`);
        }
    }

    
    checkEmpty('activity_name', 'star_activity_name');
    checkEmpty('category', 'star_category'); 
    checkEmpty('activity_date', 'star_date');
    checkEmpty('group_size', 'star_group_size');
    checkEmpty('place', 'star_place');
    checkEmpty('signup_deadline', 'star_deadline');



    const activityDateInput = document.getElementById('activity_date').value;
    const deadlineInput = document.getElementById('signup_deadline').value;

    if (activityDateInput && deadlineInput) {
        const actDate = new Date(activityDateInput);
        const closeDate = new Date(deadlineInput);
        const today = new Date();
        today.setHours(0, 0, 0, 0);
        
        if (actDate < today) {
            alert('The activity date cannot be in the past.');
            document.getElementById('activity_date').classList.add('error_border');
            isValid = false;
            console.log(`❌ ไม่ผ่าน: วันที่จัดกิจกรรมย้อนอดีต`);
        } else if (closeDate > actDate || closeDate < today) {
            alert('The sign-up deadline cannot be after the activity date.');
            document.getElementById('signup_deadline').classList.add('error_border');
            isValid = false;
            console.log(`❌ ไม่ผ่าน: ปิดรับสมัครช้ากว่าวันจัดกิจกรรม`);
        } else {
            console.log(`✅ ผ่าน: ตรรกะวันเวลาถูกต้อง`);
        }
    }

    if (qCheck && qCheck.checked) {
        const qInputs = document.querySelectorAll('.q_input');
        qInputs.forEach((input, index) => {
            if (input.value.trim() === '') {
                input.classList.add('error_border');
                isValid = false; 
                console.log(`❌ ไม่ผ่าน: ช่องคำถามที่ ${index + 1} ปล่อยว่างไว้`);
            } else {
                input.classList.remove('error_border');
                console.log(`✅ ผ่าน: ช่องคำถามที่ ${index + 1} มีข้อมูล`);
            }
        });
    }


    
    if (!isValid) {
        console.log("🛑 สรุป: ข้อมูลไม่ผ่าน! โค้ดหยุดการทำงาน ไม่ยอมให้ Submit");
        alert("กรอกข้อมูลให้ครบ")
    } else {
        console.log("🟢 สรุป: ข้อมูลถูกต้อง 100%! กำลังส่งข้อมูลไปบันทึก...");
        
        document.getElementById('activity_form').submit();
    }
    console.log("----------------------------");
});

const groupSizeInput = document.getElementById('group_size');

if (groupSizeInput) {
    groupSizeInput.addEventListener('input', function() {
  
        if (this.value !== '' && parseFloat(this.value) < 1) {
            this.value = 1; 
        }
    });
}