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
        if (this.checked && qList.querySelectorAll('.question_item').length === 0) {
            if (btnAddQ) btnAddQ.click();
        }
    });
}

if (btnAddQ) {
    btnAddQ.addEventListener('click', function() {
        const currentQuestions = qList.querySelectorAll('.question_item').length;
        if (currentQuestions < 5) {
                const newDiv = document.createElement('div');
                newDiv.className = 'question_item';
                newDiv.style.cssText = 'margin-bottom: 15px;'; 
                
                newDiv.innerHTML = `
                    <div style="display: flex; gap: 10px; align-items: center;">
                        <button type="button" class="btn_remove_q" style="background: #6C4ED9; color: white; border: none; border-radius: 50%; width: 25px; height: 25px; cursor: pointer; font-weight: bold; flex-shrink: 0;">-</button>
                        <input type="text" name="QuestionTexts" class="form_control q_input" placeholder="Add Question">
                    </div>
                    <small class="error_text q_error_msg" style="display: none; margin-left: 35px; color: var(--error-default);">Please enter your question.</small>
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

if (ageInput) {
    ageInput.addEventListener('input', function() {
        if (this.value !== '' && parseFloat(this.value) < 1) {
            this.value = 1; 
        }
    });
}

document.getElementById('btn_next').addEventListener('click', function(e) {
    e.preventDefault(); 
    let isValid = true;

    console.log("--- 🚀 เริ่มเช็คข้อมูล Form ---");

    function checkEmpty(inputId, starId, errorMsgId) {
        const inputEl = document.getElementById(inputId);
        const errorMsgEl = document.getElementById(errorMsgId);
        if (!inputEl) {
            console.log(`⚠️ หาช่องกรอกไม่เจอ: ID = ${inputId}`);
            return;
        }
        
        if (inputEl.value.trim() === '') {
            inputEl.classList.add('error_border');
            if (errorMsgEl) errorMsgEl.style.display = 'block';
            isValid = false; 
            console.log(`❌ ไม่ผ่าน: ช่อง [${inputId}] ปล่อยว่างไว้`);
        } else {
            inputEl.classList.remove('error_border'); 
            if (errorMsgEl) errorMsgEl.style.display = 'none';
            console.log(`✅ ผ่าน: ช่อง [${inputId}] มีข้อมูลคือ "${inputEl.value}"`);
        }
    }
    
    checkEmpty('activity_name', 'star_activity_name','er_activity_name');
    checkEmpty('category', 'star_category','er_activity_category'); 
    checkEmpty('activity_date', 'star_date','er_activity_date');
    checkEmpty('group_size', 'star_group_size');
    checkEmpty('place', 'star_place','er_activity_place');
    checkEmpty('signup_deadline', 'star_deadline','er_sign_up_deadline');

    const activityDateInput = document.getElementById('activity_date').value;
    const deadlineInput = document.getElementById('signup_deadline').value;

    if (activityDateInput && deadlineInput) {
        const actDate = new Date(activityDateInput);
        const closeDate = new Date(deadlineInput);
        const today = new Date();
        today.setHours(0, 0, 0, 0);

       
        const errDateMsg = document.getElementById('er_activity_date');
        const errDeadlineMsg = document.getElementById('er_sign_up_deadline');

        
        if (errDateMsg) errDateMsg.innerText = 'Please enter activity date.';
        if (errDeadlineMsg) errDeadlineMsg.innerText = 'Please enter sign-up deadline.';

        if (actDate < today) {
            document.getElementById('activity_date').classList.add('error_border');
            if (errDateMsg) {
                errDateMsg.innerText = 'The activity date cannot be in the past.';
                errDateMsg.style.display = 'block';
            } 
            isValid = false;
            // console.log(`❌ ไม่ผ่าน: วันที่จัดกิจกรรมย้อนอดีต`);
            
/*        } else if (closeDate > actDate || closeDate < today) {
           document.getElementById('signup_deadline').classList.add('error_border');
            if (errDeadlineMsg) {
                if (closeDate < today) {
                    errDeadlineMsg.innerText = 'The sign-up deadline cannot be in the past.';
                } else {
                    errDeadlineMsg.innerText = 'The sign-up deadline cannot be after the activity date.';
                }
                errDeadlineMsg.style.display = 'block'; 
            }
            isValid = false;
            console.log(`❌ ไม่ผ่าน: ปิดรับสมัครช้ากว่าวันจัดกิจกรรม`);
            
        } else {
            console.log(`✅ ผ่าน: ตรรกะวันเวลาถูกต้อง`);
        }
    }*/
          } else if (closeDate > actDate ) {
           document.getElementById('signup_deadline').classList.add('error_border');
            if (errDeadlineMsg) {
                if (closeDate < today) {
                    errDeadlineMsg.innerText = 'The sign-up deadline cannot be in the past.';
                } else {
                    errDeadlineMsg.innerText = 'The sign-up deadline cannot be after the activity date.';
                }
                errDeadlineMsg.style.display = 'block'; 
            }
            isValid = false;
            console.log(`❌ ไม่ผ่าน: ปิดรับสมัครช้ากว่าวันจัดกิจกรรม`);
            
        } else {
            console.log(`✅ ผ่าน: ตรรกะวันเวลาถูกต้อง`);
        }
    }

   if (qCheck && qCheck.checked) {
        const qItems = document.querySelectorAll('.question_item');
        const errNoQuestion = document.getElementById('err_msg_no_question'); 

        if (qItems.length === 0) {
            if (errNoQuestion) errNoQuestion.style.display = 'block'; 
            isValid = false;
        } else {
            if (errNoQuestion) errNoQuestion.style.display = 'none'; 
            
            qItems.forEach((item, index) => {
                const input = item.querySelector('.q_input');
                const errorMsg = item.querySelector('.q_error_msg');
                
                if (input.value.trim() === '') {
                    input.classList.add('error_border');
                    if (errorMsg) errorMsg.style.display = 'block';
                    isValid = false; 
                } else {
                    input.classList.remove('error_border');
                    if (errorMsg) errorMsg.style.display = 'none';
                }
            });
        }
    } else {
        const errNoQuestion = document.getElementById('err_msg_no_question');
        if (errNoQuestion) errNoQuestion.style.display = 'none';
    }
    
    if (!isValid) {
        console.log("🛑 สรุป: ข้อมูลไม่ผ่าน! โค้ดหยุดการทำงาน ไม่ยอมให้ Submit");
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