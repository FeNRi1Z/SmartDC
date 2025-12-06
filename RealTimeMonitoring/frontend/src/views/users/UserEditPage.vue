<template>
  <div class="register-container">
    <!-- Left Panel - Blue Gradient with Icon -->
    <div v-if="!isMobile" class="left-panel">
      <div class="icon-container">
        <img
          src="../../assets/images/logo/SmartDC_logo.png"
          class="logo"
          alt="SmartDC_Logo"
        />
      </div>
    </div>

    <!-- Right Panel - Form -->
    <div class="right-panel" :class="{ mobile: isMobile }">
      <h1 class="form-title">Edit your information</h1>
      <p class="form-subtitle">Use the form below to edit your information.</p>

      <el-form
        ref="editFormRef"
        :model="editForm"
        :rules="rules"
        label-position="top"
      >
        <!-- Name and Surname Row -->
        <div class="form-row">
          <el-form-item label="Name" prop="first_name" class="form-item-half">
            <el-input v-model="editForm.first_name" placeholder="e.g. John" />
          </el-form-item>

          <el-form-item label="Surname" prop="last_name" class="form-item-half">
            <el-input v-model="editForm.last_name" placeholder="e.g. Doe" />
          </el-form-item>
        </div>

        <div class="form-row">
          <!-- Username -->
          <el-form-item label="Username" prop="username" class="form-item-half">
            <el-input v-model="editForm.username" />
          </el-form-item>

          <!-- Email Address -->
          <el-form-item
            label="Email Address"
            prop="email"
            class="form-item-half"
          >
            <el-input
              v-model="editForm.email"
              placeholder="e.g. johndoe@example.com"
            />
          </el-form-item>
        </div>

        <!-- Address -->
        <el-form-item label="Address" prop="address" class="form-item-half">
          <el-input
            v-model="editForm.address"
            :autosize="{ minRows: 4, maxRows: 8 }"
            type="textarea"
          />
        </el-form-item>

        <div class="form-row">
          <!-- Post Code -->
          <el-form-item
            label="Post Code"
            prop="post_code"
            class="form-item-half"
          >
            <el-input v-model="editForm.post_code" />
          </el-form-item>
          <!-- Phone -->
          <el-form-item label="Phone" prop="phone" class="form-item-half">
            <el-input v-model="editForm.phone" />
          </el-form-item>
        </div>
      </el-form>

      <!-- Submit Button -->
      <div class="submit-item">
        <button v-if="isEdited" class="reset-btn" @click="onReset">
          Reset
        </button>
        <el-button
          color="var(--primary-color)"
          class="submit-button"
          :class="{ mobile: isMobile }"
          @click="onSave"
        >
          Save
        </el-button>
      </div>
    </div>
  </div>
</template>

<script>
import api from '../../api/axios';

import { mapState } from 'pinia';
import { useUiStore } from '../../store/ui';
import { ElMessage } from 'element-plus';

export default {
  name: 'UserEditPage',

  data() {
    return {
      isEdited: false,
      original: {}, // = เก็บข้อมูลก่อนแก้ไข

      editForm: {
        first_name: '',
        last_name: '',
        username: '',
        email: '',
        address: '',
        post_code: '',
        phone: '',
      },

      rules: {
        first_name: [
          { required: true, message: 'Please enter name', trigger: 'blur' },
        ],
        last_name: [
          { required: true, message: 'Please enter surname', trigger: 'blur' },
        ],
        username: [
          { required: true, message: 'Username is required', trigger: 'blur' },
          { min: 3, message: 'At least 3 characters', trigger: 'blur' },
        ],
        email: [
          { required: true, message: 'Email is required', trigger: 'blur' },
          { type: 'email', message: 'Invalid email', trigger: 'blur' },
        ],
        password: [
          { min: 6, message: 'At least 6 characters', trigger: 'blur' },
        ],
        confirmPassword: [
          {
            validator(rule, value, callback) {
              if (value !== this.editForm.password) {
                callback(new Error("Passwords don't match"));
              } else callback();
            },
            trigger: 'blur',
          },
        ],

        address: [
          { required: true, message: 'Please enter address', trigger: 'blur' },
          { min: 5, message: 'Address too short', trigger: 'blur' },
        ],

        post_code: [
          { required: true, message: 'Post code required', trigger: 'blur' },
        ],
        phone: [
          { required: true, message: 'Phone required', trigger: 'blur' },
          {
            pattern: /^[0-9]{9,10}$/,
            message: 'Invalid phone number',
            trigger: 'blur',
          },
        ],
      },
    };
  },

  computed: {
    ...mapState(useUiStore, ['isMobile']),
  },
  watch: {
    editForm: {
      handler(newVal) {
        if (JSON.stringify(newVal) !== JSON.stringify(this.original))
          this.isEdited = true;
        else this.isEdited = false;
      },
      deep: true,
    },
  },

  async created() {
    await this.fetchUser();
  },

  methods: {
    async fetchUser() {
      try {
        const storedUser = JSON.parse(localStorage.getItem('user'));
        if (!storedUser || !storedUser.id) {
          ElMessage.error('User not found, please login again.');
          this.$router.push('/login');
          return;
        }

        const userId = storedUser.id;

        const res = await api.get(`/Auth/user/${userId}`);

        this.original = {
          first_name: res.data.first_name,
          last_name: res.data.last_name,
          username: res.data.username,
          email: res.data.email,
          address: res.data.address,
          post_code: res.data.post_code,
          phone: res.data.phone,
        };

        this.editForm = {
          first_name: res.data.first_name,
          last_name: res.data.last_name,
          username: res.data.username,
          email: res.data.email,
          address: res.data.address,
          post_code: res.data.post_code,
          phone: res.data.phone,
        };

        this.isEdited = false;
      } catch (err) {
        console.error(err);
        ElMessage.error('Failed to load user information');
      }
    },
    onReset() {
      this.editForm = { ...this.original };
      this.isEdited = false;
    },
    async onSave() {
      this.$refs.editFormRef.validate(async (valid) => {
        if (!valid) return;

        const storedUser = JSON.parse(localStorage.getItem('user'));
        const userId = storedUser?.id;

        try {
          await api.put(`/Auth/user/${userId}`, {
            ...this.editForm,
          });

          ElMessage.success('Your information has been updated!');
          await this.fetchUser();
          this.isEdited = false;
        } catch (error) {
          const msg = error.response?.data?.message || 'Failed to update user.';
          ElMessage.error(msg);
        }
      });
    },
  },
};
</script>

<style scoped>
.register-container {
  display: flex;
  width: 100%;
  border-radius: 5px;
  overflow: hidden;
  margin-top: 30px;
}

/* Left Panel - Blue Gradient */
.left-panel {
  width: 25%;
  background: linear-gradient(180deg, #89addd 0%, #608ec9 50%, #365885 95%);
  display: flex;
  align-items: flex-end;
  justify-content: flex-start;
  padding-bottom: 0;
  padding-left: 0;
  position: relative;
  overflow: hidden;
}

/* ===== DEFAULT (Desktop) ===== */
.icon-container {
  aspect-ratio: 1/1;
  width: clamp(180px, 20vw, 300px);
  height: clamp(180px, 20vw, 300px);

  background: var(--septenary-color);
  border-radius: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.15);
  position: absolute;
  bottom: -48px;
  left: -48px;
}

.logo {
  width: clamp(100px, 10vw, 200px);
  height: clamp(100px, 10vw, 200px);
}

/* Right Panel - Form */
.right-panel {
  width: 75%;
  background: var(--senary-color);
  padding: 80px 80px 200px 80px;
}

.right-panel.mobile {
  width: 100%;
  padding: 20px;
}

.form-title {
  font-size: 42px;
  font-weight: 700;
  color: var(--primary-color);
  margin: 0 0 8px 0;
  line-height: 1.2;
}

.form-subtitle {
  font-size: 15px;
  color: var(--primary-color);
  margin: 0 0 40px 0;
  font-weight: 400;
}

/* Form Row for Name and Surname */
.form-row {
  display: flex;
  gap: 20px;
  margin-bottom: 0;
}

.form-item-half {
  flex: 1;
  margin-bottom: 24px;
}

.submit-item {
  margin-top: 30px;
  margin-bottom: 0;
  display: flex;
  justify-content: flex-end;
}

.reset-btn {
  color: #aaa;
  background: none;
  border: none;
  margin: 0 0.5rem;
  cursor: pointer;
}
.reset-btn:hover {
  color: var(--danger-color);
  text-decoration: underline;
}

.submit-button {
  min-width: 240px;
  padding: 20px 40px;
  font-size: 16px;
  font-weight: 600;
}
.submit-button.mobile {
  width: 100%;
}
</style>
