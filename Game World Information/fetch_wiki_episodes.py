import urllib.request
import json
import urllib.parse
import re
import os

WIKI_API_URL = "https://avantris.fandom.com/api.php"

CAMPAIGN_CATEGORIES = {
    "icebound": "Category:Icebound_Episodes",
    "curse-of-strahdanya": "Category:Curse_of_Strahdanya_Episodes",
    "beneath-dark-wings": "Category:Beneath_Dark_Wings_Episodes",
    "edge-of-midnight": "Category:Edge_of_Midnight_Episodes",
    "once-upon-a-witchlight": "Category:Once_Upon_a_Witchlight_Episodes",
    "uprooted": "Category:Uprooted_Episodes",
    "stardust-rhapsody": "Category:Stardust_Rhapsody_Episodes",
    "neon-odyssey": "Category:Neon_Odyssey_Episodes"
}

def get_category_members(category_name):
    print(f"Fetching members for category: {category_name}")
    params = {
        "action": "query",
        "list": "categorymembers",
        "cmtitle": category_name,
        "cmlimit": "500",
        "format": "json"
    }
    
    url = f"{WIKI_API_URL}?{urllib.parse.urlencode(params)}"
    req = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
    
    try:
        with urllib.request.urlopen(req) as response:
            data = json.loads(response.read().decode('utf-8'))
            members = data.get("query", {}).get("categorymembers", [])
            return members
    except Exception as e:
        print(f"Error fetching {category_name}: {e}")
        return []

def get_page_summary(page_id):
    params = {
        "action": "query",
        "prop": "extracts",
        "exintro": "1",
        "explaintext": "1",
        "pageids": page_id,
        "format": "json"
    }
    url = f"{WIKI_API_URL}?{urllib.parse.urlencode(params)}"
    req = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
    
    try:
        with urllib.request.urlopen(req) as response:
            data = json.loads(response.read().decode('utf-8'))
            pages = data.get("query", {}).get("pages", {})
            page_data = pages.get(str(page_id), {})
            extract = page_data.get("extract", "")
            return extract
    except Exception as e:
        return ""

def main():
    database = {}
    
    for campaign_id, category in CAMPAIGN_CATEGORIES.items():
        print(f"\nProcessing {campaign_id}...")
        members = get_category_members(category)
        
        episodes_list = []
        for index, member in enumerate(members):
            title = member.get("title")
            page_id = member.get("pageid")
            
            # Simple clean up of title (e.g. remove "Episode" or campaign prefix if needed)
            clean_title = re.sub(r'^(Episode \d+:\s*|Chapter \d+:\s*)', '', title, flags=re.IGNORECASE)
            
            print(f"  [{index+1}/{len(members)}] Fetching summary for: {title}")
            summary = get_page_summary(page_id)
            if not summary:
                summary = "A thrilling episode in the Legends of Avantris chronicles."
            
            # Extract episode number
            ep_match = re.search(r'(?:Episode|Chapter)\s*(\d+)', title, re.IGNORECASE)
            ep_num = f"Ep. {ep_match.group(1)}" if ep_match else f"Ep. {index+1}"
            
            ep_data = {
                "num": ep_num,
                "title": clean_title,
                "summary": summary[:200] + "..." if len(summary) > 200 else summary
            }
            episodes_list.append(ep_data)
            
        database[campaign_id] = episodes_list
        
    # Save the output database
    output_path = "c:\\Users\\heath\\Game World Information\\fetched_episodes.json"
    with open(output_path, "w", encoding="utf-8") as f:
        json.dump(database, f, indent=4, ensure_ascii=False)
        
    print(f"\nDatabase complete! Saved {len(database)} campaigns' episodes to {output_path}")

if __name__ == "__main__":
    main()
