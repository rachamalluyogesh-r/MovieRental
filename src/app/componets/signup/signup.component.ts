import { Component,OnInit } from '@angular/core';
import { FormBuilder, FormGroup,Validator, Validators } from '@angular/forms';
import { AuthService } from 'src/app/services/auth.service';


@Component({
  selector: 'app-signup',
  templateUrl: './signup.component.html',
  styleUrls: ['./signup.component.css']
})
export class SignupComponent implements OnInit {
  type:string="password";
  isText:boolean=false;
  eyeIcon:string="fa-eye-slash";
  signUpForm!: FormGroup;
  emailFocused:boolean=false;
  constructor(private fb:FormBuilder,private auth: AuthService){}
  ngOnInit(): void {
    this.signUpForm=this.fb.group({
      userName:[''],
      Role:[''],
      MembershipType:[''],
      Email:[''],
      CreatedAt:[''],
      passwordHash:['']
    });
  }

  hideShowPass(){
    this.isText=!this.isText;
    this.isText?this.eyeIcon="fa-eye":this.eyeIcon="fa-eye-slash";
    this.isText?this.type="text":this.type="password";

  }
  onSignup(){
      this.auth.signUp(this.signUpForm.value)
      .subscribe({next:(res=>{alert(res.message);
        this.signUpForm.reset();
      })
    ,error:(err=>{alert(err?.error.message)

    })
  })
  console.log(this.signUpForm.value)
    
  }

}
