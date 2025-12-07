using System.Text.Json;

namespace Ultra_Reader
{
	public partial class Form1 : Form
	{
		private string guild;
		private string current = string.Empty;
		private List<Message> messages = new();
		private List<Channel> channels = new();
		private HttpClient client = new HttpClient();
		public Form1(string guild, string token)
		{
			this.guild = guild;
			InitializeComponent();
			client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bot {token}");
			LoadChannels();
		}
		private void more_Click(object sender, EventArgs e)
		{
			LoadMessages(current, messages.Last().id);
		}
		private void LoadChannels()
		{
			channel.Items.Clear();
			channels.Clear();
			string json = client.GetStringAsync("https://discord.com/api/v10/guilds/" + guild + "/channels").Result;
			List <Channel>? ch = JsonSerializer.Deserialize<List<Channel>>(json);
			if (ch != null)
			{
				foreach (Channel c in ch)
				{
					if (c.name != null && (c.type == 0 || c.type == 5))
					{
						channels.Add(c);
						channel.Items.Add(c.name);
					}
				}
			}
		}
		private void LoadMessages(string ch, string? from = null)
		{
			if (from == null)
			{
				message.Items.Clear();
				messages.Clear();
			}
			string url = "https://discord.com/api/v10/channels/ " + ch + " /messages?limit=50";
			if (from != null)
			{
				url += "&before=" + from;
			}
			string resp = client.GetStringAsync(url).Result;
			List<Message>? nzx = JsonSerializer.Deserialize<List<Message>>(resp);
			if (nzx != null)
			{
				messages.AddRange(nzx);
				foreach (Message message in nzx)
				{
					if (message.author != null && message.author.username != null && message.content != null)
					{
						this.message.Items.Add(message.author.username + " » " + message.content);
					}
				}
			}
		}
		private void listBox1_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (message.SelectedIndex >= 0)
			{
				//Clipboard.SetText("https://discord.com/channels/" + guild + "/" + channels[channel.SelectedIndex].id + "/" + messages[message.SelectedIndex].id);
				Clipboard.SetText(messages[message.SelectedIndex].content);
			}
		}
		private void channels_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool mode = channel.SelectedIndex >= 0;
			if (mode)
			{
				Channel selected = channels[channel.SelectedIndex];
				if (selected.id != null)
				{
					current = selected.id;
					LoadMessages(selected.id);
				}
			}
			more.Enabled = mode;
		}
		private void channel_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (channel.SelectedIndex >= 0)
			{
				Clipboard.SetText(channels[channel.SelectedIndex].id);
			}
		}
	}
	class Message
	{
		public string? id { get; set; }
		public string? content { get; set; }
		public Author? author { get; set; }
	}
	class Channel
	{
		public string? id { get; set; }
		public string? name { get; set; }
		public int type { get; set; }
	}
	class Author
	{
		public string? username { get; set; }
	}
}