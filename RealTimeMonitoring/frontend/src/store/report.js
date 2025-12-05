import { defineStore } from 'pinia';
import api from '../api/axios';

import { ElMessage } from 'element-plus';

export const useReportStore = defineStore('report', {
  state: () => ({
    template: null,
  }),
  actions: {
    async createTemplate() {
      try {
        const res = await api.post('/api/reports', {
          report_name: 'Untitled Report',
        });
        return res.data;
      } catch (err) {
        console.error('Create template error:', err);
        throw err;
      }
    },
    async loadTemplate(report_id) {
      try {
        const res = await api.get(`/api/reports/${report_id}`);
        this.template = res.data;
        return res.data;
      } catch (err) {
        console.error('Load template error:', err);
        this.template = null;
        throw err;
      }
    },
    async updateTemplate(id, payload) {
      try {
        const res = await api.put(`/api/reports/${id}`, payload);
        this.template = res.data;
        ElMessage({
          message: 'Template saved successfully',
          type: 'success',
          duration: 1200,
        });
        return res.data;
      } catch (err) {
        console.error('Update template error:', err);
        ElMessage({
          message: 'Failed to save template. Please try again.',
          type: 'error',
          duration: 1500,
        });
        throw err;
      }
    },
    async deleteReport(id) {
      try {
        await api.delete(`/api/reports/${id}`);
        ElMessage({
          message: `Template deleted successfully`,
          type: 'success',
          duration: 1000,
        });
        this.template = null;
        return true;
      } catch (err) {
        console.error('Delete template error:', err);
        ElMessage({
          message: `Failed to delete template`,
          type: 'error',
          duration: 1200,
        });
        return false;
      }
    },
    async generatePdf(id, range, file_name) {
      try {
        const res = await api.post(`/api/reports/${id}/pdf`, range, {
          responseType: 'blob',
        });

        const blob = new Blob([res.data], { type: 'application/pdf' });
        const url = window.URL.createObjectURL(blob);

        const link = document.createElement('a');
        link.href = url;
        const fileName = file_name || this.template.report_name;
        link.download = `${fileName}.pdf`;
        document.body.appendChild(link);
        link.click();
        link.remove();

        window.URL.revokeObjectURL(url);

        ElMessage({
          message: 'PDF generated successfully',
          type: 'success',
          duration: 1200,
        });

        return true;
      } catch (err) {
        this.generateLoading = false;
        console.error('Generate PDF error:', err);

        ElMessage({
          message: 'Failed to generate PDF',
          type: 'error',
          duration: 1500,
        });
        return false;
      }
    },
  },
});
