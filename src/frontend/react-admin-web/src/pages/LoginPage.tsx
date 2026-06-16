import { useState } from 'react';
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  Container,
  FormControl,
  InputLabel,
  MenuItem,
  Select,
  Typography,
} from '@mui/material';
import LockOutlinedIcon from '@mui/icons-material/LockOutlined';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const devUsers = [
  { username: 'admin', label: 'Admin (DOMAIN\\Admins)' },
  { username: 'manager', label: 'Manager (DOMAIN\\App-Managers)' },
  { username: 'user', label: 'User (DOMAIN\\App-Users)' },
];

export function LoginPage() {
  const [username, setUsername] = useState('admin');
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async () => {
    setError(null);
    setIsSubmitting(true);
    try {
      await login(username);
      navigate('/');
    } catch {
      setError('Accesso non riuscito. Verifica le credenziali o la connessione al backend.');
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <Box
      sx={{
        minHeight: '100vh',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        background: 'linear-gradient(135deg, #1e3a5f 0%, #0f172a 100%)',
        p: 2,
      }}
    >
      <Container maxWidth="sm">
        <Card elevation={8}>
          <CardContent sx={{ p: 4 }}>
            <Box sx={{ textAlign: 'center', mb: 3 }}>
              <LockOutlinedIcon color="primary" sx={{ fontSize: 48, mb: 1 }} />
              <Typography variant="h4" gutterBottom>
                ReactAdmin
              </Typography>
              <Typography color="text.secondary">
                Accesso con Active Directory (mock in sviluppo)
              </Typography>
            </Box>

            {error && (
              <Alert severity="error" sx={{ mb: 2 }}>
                {error}
              </Alert>
            )}

            <FormControl fullWidth sx={{ mb: 3 }}>
              <InputLabel id="user-select-label">Utente di sviluppo</InputLabel>
              <Select
                labelId="user-select-label"
                value={username}
                label="Utente di sviluppo"
                onChange={(event) => setUsername(event.target.value)}
              >
                {devUsers.map((user) => (
                  <MenuItem key={user.username} value={user.username}>
                    {user.label}
                  </MenuItem>
                ))}
              </Select>
            </FormControl>

            <Button
              fullWidth
              variant="contained"
              size="large"
              disabled={isSubmitting}
              onClick={() => void handleSubmit()}
            >
              {isSubmitting ? 'Accesso in corso...' : 'Accedi'}
            </Button>
          </CardContent>
        </Card>
      </Container>
    </Box>
  );
}
