<template>
    <div class="login">
        <div class="Welcome">
            <div class="text">Welcome </div>
        </div>
        <el-form
        :label-position="top"
        
        >
        <h1>Sign In</h1>
        <el-form-item label="Email" label-position="top" class="email-label">
            <el-input 
            v-model="email" 
            placeholder="test1234@gmail.com"
            type="email"
            class="email-input"
            ></el-input>
        </el-form-item>
        <el-form-item label="Password" label-position="top" class="password-label">
            <el-input
            v-model="password"
            type="password"
            placeholder="Enter your password"
            show-password
            class="password-input"
            ></el-input>
        </el-form-item>
        <el-form-item class="actions">
            <el-checkbox v-model="rememberMe">Remember Me</el-checkbox>
            <el-button type="primary" @click="onSubmit('true')" >Login</el-button>
        </el-form-item>
        </el-form>
    </div>

</template>

<script>
export default {
    name: 'Login',
    data(){
        return{
            email: '',
            password: '',
            rememberMe: false
        }
    },
    methods:{
        onSubmit(result){
            console.log('Email:', this.email);
            alert('Login Successful');

    }
}
}
</script>

<style scoped>
.login{
    display: flex;
    flex-direction: row;
    align-items: center;
}
.Welcome{
    width: 850px;
    height: 1024px;
    background: linear-gradient(
    180deg,
    rgba(138, 174, 224, 1) 0%,
    rgba(99, 142, 203, 1) 50%,
    rgba(57, 88, 134, 1) 100%
  );
}
.text{
    align-items: center;
    color: #ffffff;
    display: flex;
    font-family: "Inter-Regular", Helvetica;
    font-size: 140px;
    font-weight: 400;
    height: 245px;

    letter-spacing: 0;
    line-height: normal;
    position: absolute;
    top: 30%;
    left: 8%;
}
.el-form{
    background-color: var(--foundationseptenarynormal);
  height: 1024px;
  top: 0;
  width: 590px;
}
h1{
    font-size: 96px;
    font-family: "Inter", Helvetica;
    font-weight: bold;
    color: var(--foundationprimarydark-hover);
    margin-left: 5%;
}
:deep(.el-form-item__label),:deep(.el-checkbox__label){
    font-size: 24px;
    color: var(--foundationprimarydark-hover);
    font-family: "Inter", Helvetica;

    margin-top: 3%;
    margin-left: 5%;
}
.el-checkbox{
    margin-left: 5%;
}
.el-input{
    width: 441px;
    height: 81px;
    font-size: 16px;
    font-family: "Inter", Helvetica;
    margin-left: 5%;
    margin-top: 3%;
}
:deep(.el-input__inner::placeholder) {
  color: var(--foundation-primarylight-active);
  opacity: 1;     
  font-size: 16px;
  font-family: "Inter", Helvetica;
}
.actions {
  display: flex;
  flex-direction: column;
  align-items: flex-start; /* checkbox ชิดซ้าย */
  gap: 20px;
}

.el-button{
    margin-top: 10%;
    margin-left: 5%;
    width: 441px;
    height: 81px;
    font-size: 36px;
    font-family: "Inter", Helvetica;
    background-color: var(--foundationsecondarynormal);
    color: var(--foundationseptenarynormal);
}
.el-button:hover{
    background-color: var(--foundationprimarynormal);
    color: var(--foundationseptenarynormal);
}
</style>