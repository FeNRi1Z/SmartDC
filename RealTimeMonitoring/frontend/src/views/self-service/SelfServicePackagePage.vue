<template>
  <div class="content-wrapper">
    <div class="header">
      <h2>Packages Management</h2>
    </div>

    <!-- Edit Package Modal -->
    <BaseModal
      :visible="isPackageModalOpen"
      title="Edit Package"
      :width="'40%'"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      :is-delete-btn="true"
      @update:visible="isPackageModalOpen = $event"
      @confirm="handleEditPackage('edit')"
      @confirm-delete="handleEditPackage('delete')"
    >
      <div class="modal-content-wrapper">
        <el-form
          ref="editPackageForm"
          :model="editForm"
          :rules="rules"
          label-position="top"
        >
          <el-form-item label="Package Name" prop="package_name">
            <el-input v-model="editForm.package_name" />
          </el-form-item>

          <el-form-item label="Package Details" prop="package_details">
            <el-input
              v-model="editForm.package_details"
              type="textarea"
              :autosize="{ minRows: 6, maxRows: 6 }"
            />
          </el-form-item>

          <div class="form-row">
            <el-form-item label="Value" prop="value" class="form-item-half">
              <el-input v-model="editForm.value">
                <template #suffix>{{ editForm.unit }}</template>
              </el-input>
            </el-form-item>

            <el-form-item label="Service Type" class="form-item-half">
              <el-input v-model="editForm.package_type" disabled />
            </el-form-item>
          </div>

          <el-form-item label="Price (THB)" prop="price">
            <el-input-number
              v-model="editForm.price"
              :min="0"
              :step="100"
              style="width: 100%"
            />
          </el-form-item>
        </el-form>
      </div>

      <template #footer>
        <el-button text @click="isPackageModalOpen = false">Close</el-button>
        <el-button color="var(--primary-color)" @click="handleEditPackage"
          >Save</el-button
        >
      </template>
    </BaseModal>

    <!-- Add Package Modal -->
    <BaseModal
      :visible="isAddPackageModalOpen"
      title="Add Package"
      :width="'40%'"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      @update:visible="isAddPackageModalOpen = $event"
      @confirm="handleAddPackage"
    >
      <div class="modal-content-wrapper">
        <el-form
          ref="addPackageForm"
          :model="addForm"
          :rules="addRules"
          label-position="top"
        >
          <el-form-item label="Package Name" prop="package_name">
            <el-input v-model="addForm.package_name" />
          </el-form-item>

          <el-form-item label="Package Details" prop="package_details">
            <el-input
              v-model="addForm.package_details"
              type="textarea"
              :autosize="{ minRows: 6, maxRows: 6 }"
            />
          </el-form-item>

          <div class="form-row">
            <el-form-item label="Value" prop="value" class="form-item-half">
              <el-input :key="selectedUnit" v-model="addForm.value">
                <template #suffix>{{ selectedUnit }}</template>
              </el-input>
            </el-form-item>

            <el-form-item
              label="Package Type"
              prop="service_type_id"
              class="form-item-half"
            >
              <el-select
                v-model="addForm.service_type_id"
                placeholder="Select Package Type"
                filterable
                :disabled="isAddColocation"
              >
                <el-option
                  v-for="t in serviceTypeOptions.filter((st) =>
                    !isAddColocation
                      ? st.type_name != 'Colocation (KVA)'
                      : true,
                  )"
                  :key="t.value"
                  :label="t.type_name"
                  :value="t.value"
                />
              </el-select>
            </el-form-item>
          </div>

          <el-form-item label="Price (THB)" prop="price">
            <el-input-number
              v-model="addForm.price"
              :min="0"
              :step="100"
              style="width: 100%"
            />
          </el-form-item>
        </el-form>
      </div>

      <template #footer>
        <el-button text @click="isAddPackageModalOpen = false">Close</el-button>
        <el-button color="var(--primary-color)" @click="handleAddPackage"
          >Save</el-button
        >
      </template>
    </BaseModal>

    <div class="main-contain">
      <div class="panel" :class="{ isSidebarCollapse: isCollapsed }">
        <div class="panel-p">
          <strong
            >Manage all service package for Self-Service Provisioning</strong
          >
        </div>
        <div class="package-wrapper">
          <div class="package-header">
            <div class="package-p">
              <span class="material-symbols-outlined"> offline_bolt </span>
              <strong>Colocation Packages</strong>
            </div>
            <el-button
              class="header-btn"
              color="var(--primary-color)"
              @click="openAddModal('colocation')"
            >
              <div class="header-btn-content">
                <span class="material-symbols-rounded"> add_box </span>
                <span v-if="!isMobile">Add</span>
              </div>
            </el-button>
          </div>
          <el-scrollbar
            max-height="300px"
            :always="true"
            style="margin-top: 1rem"
          >
            <div class="packages">
              <el-card
                v-for="pkg in packages.current_draw_cap_package"
                :key="pkg.id"
                shadow="hover"
                body-class="package-card"
                @click="openPackageModal(pkg)"
              >
                <div class="package-card-content">
                  <div class="pkg-name">{{ pkg.package_name }}</div>

                  <div class="pkg-detail">
                    <span class="material-symbols-rounded icon">bolt</span>
                    <span>{{ pkg.value }} {{ pkg.service_type_?.unit }}</span>
                  </div>

                  <div class="pkg-price">฿{{ pkg.price.toLocaleString() }}</div>
                </div>
              </el-card>
            </div>
          </el-scrollbar>
        </div>
        <div class="package-wrapper">
          <div class="package-header">
            <div class="package-p">
              <span class="material-symbols-outlined"> speed </span>
              <strong>Bandwidth Packages</strong>
            </div>
            <el-button
              class="header-btn"
              color="var(--primary-color)"
              @click="openAddModal('bandwidth')"
            >
              <div class="header-btn-content">
                <span class="material-symbols-rounded"> add_box </span>
                <span v-if="!isMobile">Add</span>
              </div>
            </el-button>
          </div>
          <el-scrollbar
            max-height="300px"
            :always="true"
            style="margin-top: 1rem"
          >
            <div class="packages">
              <el-card
                v-for="pkg in packages.bandwidth_package"
                :key="pkg.id"
                shadow="hover"
                body-class="package-card"
                @click="openPackageModal(pkg)"
              >
                <div class="package-card-content">
                  <div class="pkg-name">{{ pkg.package_name }}</div>

                  <div class="pkg-detail">
                    <span class="material-symbols-rounded icon">speed</span>
                    <span>{{ pkg.value }} {{ pkg.service_type_?.unit }}</span>
                  </div>

                  <div class="pkg-price">฿{{ pkg.price.toLocaleString() }}</div>
                </div>
              </el-card>
            </div>
          </el-scrollbar>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'pinia';
import { useUiStore } from '../../store/ui';
import { useSelfServiceStore } from '../../store/selfService';

import BaseModal from '../../components/molecules/BaseModal.vue';

import {
  ElButton,
  ElScrollbar,
  ElCard,
  ElForm,
  ElFormItem,
  ElInput,
  ElInputNumber,
  ElSelect,
  ElOption,
} from 'element-plus';
import { mapActions } from 'pinia';

export default {
  name: 'SelfServicePackagePage',
  components: {
    ElButton,
    ElScrollbar,
    ElCard,
    ElForm,
    ElFormItem,
    ElInput,
    ElInputNumber,
    ElSelect,
    ElOption,
    BaseModal,
  },
  data() {
    return {
      isPackageModalOpen: false,
      selectedPackage: null,
      editForm: {
        id: null,
        package_name: '',
        package_details: '',
        value: '',
        unit: '',
        package_type: '',
        price: 0,
      },
      rules: {
        package_name: [
          {
            required: true,
            message: 'Package name is required',
            trigger: 'blur',
          },
        ],
        package_details: [
          {
            max: 500,
            message: 'Details must not exceed 200 characters',
            trigger: 'blur',
          },
        ],
        value: [
          { required: true, message: 'Value is required', trigger: 'blur' },
          {
            validator(rule, val, callback) {
              if (isNaN(val)) callback(new Error('Value must be a number'));
              else callback();
            },
            trigger: 'blur',
          },
        ],
        price: [
          { required: true, message: 'Price is required', trigger: 'blur' },
          {
            validator(rule, val, callback) {
              if (val < 0)
                callback(new Error('Price must be greater than or equal to 0'));
              else callback();
            },
            trigger: 'change',
          },
        ],
      },
      isAddPackageModalOpen: false,
      isAddColocation: false,
      addForm: {
        service_type_id: '',
        package_name: '',
        package_details: '',
        value: '',
        price: 0,
      },
      addRules: {
        service_type_id: [
          {
            required: true,
            message: 'Please select package type',
            trigger: 'change',
          },
        ],
        package_name: [
          {
            required: true,
            message: 'Package name is required',
            trigger: 'blur',
          },
        ],
        package_details: [
          {
            max: 500,
            message: 'Details must not exceed 500 characters',
            trigger: 'blur',
          },
        ],
        value: [
          { required: true, message: 'Value is required', trigger: 'blur' },
          {
            validator(rule, val, callback) {
              if (isNaN(val)) callback(new Error('Value must be a number'));
              else callback();
            },
            trigger: 'blur',
          },
        ],
        price: [
          { required: true, message: 'Price is required', trigger: 'change' },
          {
            validator(rule, val, callback) {
              if (val < 0)
                callback(new Error('Price must be greater than or equal to 0'));
              else callback();
            },
            trigger: 'change',
          },
        ],
      },
    };
  },
  computed: {
    ...mapState(useUiStore, ['isMobile', 'isCollapsed']),
    ...mapState(useSelfServiceStore, ['packages', 'serviceTypeOptions']),
    selectedUnit() {
      const selectedType = this.serviceTypeOptions.find(
        (t) => t.value === this.addForm.service_type_id,
      );
      if (!selectedType) return '';

      const match = selectedType.type_name.match(/\((.*?)\)/);
      return match ? match[1] : ''; // คืนค่าเฉพาะในวงเล็บ
    },
  },
  async mounted() {
    this.fetchAllPackages();
  },
  methods: {
    ...mapActions(useSelfServiceStore, [
      'fetchAllPackages',
      'editPackage',
      'deletePackage',
      'addPackage',
    ]),
    openPackageModal(pkg) {
      this.selectedPackage = pkg;

      // set values fresh from API
      this.editForm.id = pkg.id;
      this.editForm.package_name = pkg.package_name;
      this.editForm.package_details = pkg.package_details;
      this.editForm.value = pkg.value;
      this.editForm.unit = pkg.service_type_?.unit || '';
      this.editForm.package_type =
        `${pkg.service_type_?.type_name} ` + `(${pkg.service_type_?.unit})` ||
        'Unknown';
      this.editForm.price = pkg.price;

      this.isPackageModalOpen = true;

      // reset validation on next tick
      this.$nextTick(() => {
        if (this.$refs.editPackageForm) {
          this.$refs.editPackageForm.clearValidate();
        }
      });
    },
    async handleEditPackage(mode) {
      if (mode === 'delete') {
        await this.deletePackage(this.editForm.id);
        this.isPackageModalOpen = false;
      } else {
        this.$refs.editPackageForm.validate(async (valid) => {
          if (!valid) return;

          try {
            await this.editPackage(this.editForm.id, this.editForm);

            this.isPackageModalOpen = false;
          } catch (e) {
            console.error(e);
          }
        });
      }
    },
    openAddModal(mode) {
      this.isAddColocation = mode === 'colocation';

      const coloOption = this.serviceTypeOptions.find(
        (t) => t.type_name === 'Colocation (KVA)',
      );
      const firstBandwidthOption = this.serviceTypeOptions.find(
        (t) => t.type_name !== 'Colocation (KVA)',
      );

      this.addForm = {
        service_type_id: this.isAddColocation
          ? coloOption?.value || ''
          : firstBandwidthOption?.value || '',
        package_name: '',
        package_details: '',
        value: '',
        price: 0,
      };

      this.isAddPackageModalOpen = true;
      this.$nextTick(() => {
        this.$refs.addPackageForm?.clearValidate();
      });
    },
    async handleAddPackage() {
      this.$refs.addPackageForm.validate(async (valid) => {
        if (!valid) return;

        const payload = {
          service_type_id: this.addForm.service_type_id,
          package_name: this.addForm.package_name,
          package_details: this.addForm.package_details,
          value: this.addForm.value,
          price: this.addForm.price,
        };

        await this.addPackage(payload);

        this.isAddPackageModalOpen = false;
      });
    },
  },
};
</script>

<style scoped>
.content-wrapper {
  display: flex;
  flex-direction: column;
}

.header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0.5rem 0.5rem 0 0.5rem;
  margin-bottom: clamp(0.1rem, 1vw, 0.5rem);
}

.header h2 {
  color: var(--primary-color);
  font-size: clamp(1.4rem, 2vw, 1.8rem);
}

.modal-content-wrapper {
  display: flex;
  flex-direction: column;
  margin: 0.5rem;
}

.form-row {
  display: flex;
  gap: 20px;
  margin-bottom: 0;
}

.form-item-half {
  flex: 1;
  margin-bottom: 24px;
}

.main-contain {
  display: flex;
  flex-direction: column;
}

.panel {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  width: 100%;
  background-color: var(--senary-color);
  border-radius: 5px;
  padding: 1rem;
}

.panel.isSidebarCollapse {
  padding-bottom: 9.7rem;
}

.panel-p {
  color: var(--primary-color);
  font-size: clamp(0.8rem, 1.5vw, 1.4rem);
  font-weight: 400;
}

.package-wrapper {
  display: flex;
  flex-direction: column;
  padding: 1rem;
}

.package-header {
  display: flex;
  justify-content: space-between;
}

.package-p {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  font-size: clamp(1rem, 1.5vw, 1.2rem);
  color: black;
  font-weight: 600;
}

.header-btn {
  border-radius: 5px !important;
  padding: clamp(1rem, 2vw, 1.2rem) clamp(0.5rem, 2vw, 0.8rem) !important;
}

.header-btn-content {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.header-btn .material-symbols-rounded {
  font-variation-settings:
    'FILL' 0,
    'wght' 700,
    'GRAD' 0,
    'opsz' 24;
  font-size: 1.5rem;
  color: var(--septenary-color);
}

.header-btn .material-symbols-rounded.isFilled {
  font-variation-settings:
    'FILL' 1,
    'wght' 700,
    'GRAD' 0,
    'opsz' 24;
}

.header-btn span {
  font-size: 1rem;
  font-weight: 600;
}

.material-symbols-outlined {
  font-variation-settings:
    'FILL' 1,
    'wght' 400,
    'GRAD' 0,
    'opsz' 24;
}

.packages {
  display: flex;
  flex-wrap: wrap;
  justify-content: flex-start;
  padding: clamp(0.5rem, 2vw, 1rem);
  gap: clamp(0.5rem, 1.5vw, 1rem);
}

:deep(.package-card) {
  /* Responsive width */
  width: clamp(180px, 20vw, 250px);
  min-width: 150px;
  max-width: 250px;

  /* Responsive height */
  height: clamp(80px, 12vh, 150px);
  min-height: 80px;
  max-height: 150px;

  cursor: pointer;
  border-radius: 5px !important;
  transition:
    box-shadow 0.3s ease,
    transform 0.2s ease;
  padding: clamp(0.75rem, 2vw, 1.5rem) !important;
}

:deep(.package-card):hover {
  transform: translateY(-2px);
}

.package-card-content {
  display: flex;
  flex-direction: column;
  gap: clamp(0.2rem, 0.5vw, 0.4rem);
  height: 100%;
  justify-content: space-between;
}

.pkg-name {
  font-size: clamp(0.7rem, 1.2vw, 0.9rem);
  font-weight: 700;
  color: var(--primary-color);
  line-height: 1.2;
}

.pkg-detail {
  display: flex;
  align-items: center;
  gap: clamp(0.3rem, 0.8vw, 0.5rem);
  color: #333;
  font-weight: 900;
  font-size: clamp(0.85rem, 1.5vw, 1.1rem);
}

.pkg-detail .icon {
  font-size: clamp(1.2rem, 2vw, 1.5rem);
  font-weight: 900;
  color: var(--primary-color);
}

.pkg-price {
  font-size: clamp(0.85rem, 1.5vw, 1.1rem);
  font-weight: 700;
  color: #2e7d32;
}

/* Mobile devices (portrait) */
@media (min-width: 430px) and (max-width: 480px) {
  .panel {
    padding-bottom: 1rem;
  }

  .panel.isSidebarCollapse {
    padding-bottom: 1rem;
  }

  :deep(.package-card) {
    width: 150px;
    height: 80px;
    padding: 0.75rem !important;
  }

  .package-card-content {
    gap: 0.2rem;
  }

  .pkg-name {
    font-size: 0.7rem;
  }

  .pkg-detail {
    font-size: 0.85rem;
    gap: 0.3rem;
  }

  .pkg-detail .icon {
    font-size: 1rem;
  }

  .pkg-price {
    font-size: 0.85rem;
  }
}

/* Tablets */
@media (min-width: 481px) and (max-width: 768px) {
  .panel {
    padding-bottom: 1rem;
  }

  .panel.isSidebarCollapse {
    padding-bottom: 1rem;
  }

  :deep(.package-card) {
    width: 170px;
    height: calc(80px + (110px - 80px) * ((100vw - 481px) / (768px - 481px)));
  }
}

/* Small laptops */
@media (min-width: 769px) and (max-width: 1262px) {
  .panel {
    padding-bottom: 1rem;
  }

  .panel.isSidebarCollapse {
    padding-bottom: 1rem;
  }

  :deep(.package-card) {
    width: calc(220px + (240px - 220px) * ((100vw - 769px) / (1024px - 769px)));
    height: calc(
      110px + (130px - 110px) * ((100vw - 769px) / (1024px - 769px))
    );
  }
}

/* Desktop */
@media (min-width: 1263px) {
  :deep(.package-card) {
    width: 250px;
    height: 120px;
    padding: 1rem !important;
  }

  .package-card-content {
    gap: 0.4rem;
  }

  .pkg-name {
    font-size: 0.9rem;
  }

  .pkg-detail {
    font-size: 1.1rem;
    gap: 0.5rem;
  }

  .pkg-detail .icon {
    font-size: 1.5rem;
  }

  .pkg-price {
    font-size: 1.1rem;
  }
}
</style>
