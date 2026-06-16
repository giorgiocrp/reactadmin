import {
  Box,
  Card,
  CardContent,
  Chip,
  Grid,
  Stack,
  Typography,
} from '@mui/material';
import { useQuery } from '@tanstack/react-query';
import { AppLayout } from '../components/AppLayout';
import { useAuth } from '../context/AuthContext';
import { getAdGroupMappings, getPermissions, getRoles } from '../api/authApi';

function InfoCard({ title, children }: { title: string; children: React.ReactNode }) {
  return (
    <Card>
      <CardContent>
        <Typography variant="h6" gutterBottom>
          {title}
        </Typography>
        {children}
      </CardContent>
    </Card>
  );
}

export function DashboardPage() {
  const { user, hasPermission } = useAuth();

  const rolesQuery = useQuery({
    queryKey: ['roles'],
    queryFn: getRoles,
    enabled: hasPermission('roles.read'),
  });

  const permissionsQuery = useQuery({
    queryKey: ['permissions'],
    queryFn: getPermissions,
    enabled: hasPermission('permissions.read'),
  });

  const mappingsQuery = useQuery({
    queryKey: ['ad-group-mappings'],
    queryFn: getAdGroupMappings,
    enabled: hasPermission('ad-mappings.read'),
  });

  return (
    <AppLayout>
      <Stack spacing={3}>
        <Box>
          <Typography variant="h4" gutterBottom>
            Benvenuto, {user?.displayName}
          </Typography>
          <Typography color="text.secondary">
            Dashboard protetta con JWT e autorizzazione basata su permessi.
          </Typography>
        </Box>

        <Grid container spacing={3}>
          <Grid item xs={12} md={6}>
            <InfoCard title="Profilo utente">
              <Stack spacing={1}>
                <Typography><strong>Username:</strong> {user?.username}</Typography>
                <Typography><strong>Email:</strong> {user?.email}</Typography>
                <Box>
                  <Typography component="span" sx={{ mr: 1 }}><strong>Ruoli:</strong></Typography>
                  {user?.roles.map((role) => (
                    <Chip key={role} label={role} size="small" sx={{ mr: 0.5, mb: 0.5 }} color="primary" />
                  ))}
                </Box>
              </Stack>
            </InfoCard>
          </Grid>

          <Grid item xs={12} md={6}>
            <InfoCard title="Permessi effettivi">
              <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 1 }}>
                {user?.permissions.map((permission) => (
                  <Chip key={permission} label={permission} size="small" variant="outlined" />
                ))}
              </Box>
            </InfoCard>
          </Grid>

          {hasPermission('roles.read') && (
            <Grid item xs={12} md={6}>
              <InfoCard title="Ruoli (API)">
                {rolesQuery.isLoading && <Typography>Caricamento...</Typography>}
                {rolesQuery.data?.map((role) => (
                  <Box key={role.id} sx={{ mb: 1 }}>
                    <Typography fontWeight={600}>{role.name}</Typography>
                    <Typography variant="body2" color="text.secondary">{role.description}</Typography>
                  </Box>
                ))}
              </InfoCard>
            </Grid>
          )}

          {hasPermission('permissions.read') && (
            <Grid item xs={12} md={6}>
              <InfoCard title="Permessi di sistema (API)">
                {permissionsQuery.isLoading && <Typography>Caricamento...</Typography>}
                {permissionsQuery.data?.map((permission) => (
                  <Typography key={permission.id} variant="body2" sx={{ mb: 0.5 }}>
                    <strong>{permission.code}</strong> — {permission.description}
                  </Typography>
                ))}
              </InfoCard>
            </Grid>
          )}

          {hasPermission('ad-mappings.read') && (
            <Grid item xs={12}>
              <InfoCard title="Mappature Gruppi AD → Ruoli">
                {mappingsQuery.isLoading && <Typography>Caricamento...</Typography>}
                {mappingsQuery.data?.map((mapping) => (
                  <Typography key={mapping.id} variant="body2" sx={{ mb: 0.5 }}>
                    <strong>{mapping.adGroupName}</strong> → {mapping.roleName}
                  </Typography>
                ))}
              </InfoCard>
            </Grid>
          )}
        </Grid>
      </Stack>
    </AppLayout>
  );
}
